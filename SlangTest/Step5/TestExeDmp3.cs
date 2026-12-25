using System;
using System.Collections.Immutable;
using System.IO;
using System.Net.Security;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SlangTest.Step5
{
    public class TestExeDmp3
    {
        public static void TestMain()
        {
            try
            {
                // Ensure running on .NET 9+
                if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
                {
                    Console.WriteLine("Unsupported OS for this example.");
                    return;
                }

                // Create a unique assembly name
                var assemblyName = new AssemblyName("GeneratedHelloWorld");

                // Create a metadata assembly builder
                var pab = new PersistedAssemblyBuilder(assemblyName, typeof(object).Assembly);

                // Define a module
                var moduleBuilder = pab.DefineDynamicModule("MainModule");

                // Define a Program type
                var typeBuilder = moduleBuilder.DefineType("Program", TypeAttributes.Public | TypeAttributes.Class);

                // Define the Main method
                var methodBuilder = typeBuilder.DefineMethod(
                    "Main",
                    MethodAttributes.Public | MethodAttributes.Static,
                    typeof(void),
                    Type.EmptyTypes
                );

                // Generate IL for Main
                var il = methodBuilder.GetILGenerator();
                il.Emit(OpCodes.Ldstr, "Hello from generated EXE!");
                var writeLineMethod = typeof(Console).GetMethod(nameof(Console.WriteLine), new[] { typeof(string) });
                il.Emit(OpCodes.Call, writeLineMethod);
                il.Emit(OpCodes.Ret);

                // Create the type
                typeBuilder.CreateType();

                // Set entry point
                //pab.SetEntryPoint(methodBuilder, PEFileKinds.ConsoleApplication);

                // Save the assembly to disk
                //string exePath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedHelloWorld.exe");
                //using (var peStream = File.Create(exePath))
                //{
                //    pab.Save(peStream);
                //}

                // Define metadata
                //MetadataBuilder metadataBuilder = pab.GenerateMetadata(out BlobBuilder ilStream, out _);

                //ManagedPEBuilder peBuilder = new(
                //header: PEHeaderBuilder.CreateExecutableHeader(),
                //metadataRootBuilder: new MetadataRootBuilder(metadataBuilder),
                //ilStream: ilStream,
                //mappedFieldData: fieldData,
                //entryPoint: MetadataTokens.MethodDefinitionHandle(methodBuilder.MetadataToken));

                MetadataBuilder metadataBuilder = pab.GenerateMetadata(out BlobBuilder ilStream, out _, out MetadataBuilder pdbBuilder);
                MethodDefinitionHandle entryPointHandle = MetadataTokens.MethodDefinitionHandle(methodBuilder.MetadataToken);
                DebugDirectoryBuilder debugDirectoryBuilder = GeneratePdb(pdbBuilder, metadataBuilder.GetRowCounts(), entryPointHandle);

                ManagedPEBuilder peBuilder = new ManagedPEBuilder(
                                header: new PEHeaderBuilder(imageCharacteristics: Characteristics.ExecutableImage, subsystem: Subsystem.WindowsCui),
                                metadataRootBuilder: new MetadataRootBuilder(metadataBuilder),
                                ilStream: ilStream,
                                debugDirectoryBuilder: debugDirectoryBuilder,
                                entryPoint: entryPointHandle);

                BlobBuilder peBlob = new();
                peBuilder.Serialize(peBlob);

                // Create the executable:
                using FileStream fileStream = new("GeneratedHelloWorld.exe", FileMode.Create, FileAccess.Write);
                peBlob.WriteContentTo(fileStream);
                fileStream.Flush();
                
                Console.WriteLine($"Executable generated: {fileStream.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n{ex}");
            }
        }

        static DebugDirectoryBuilder GeneratePdb(MetadataBuilder pdbBuilder, ImmutableArray<int> rowCounts, MethodDefinitionHandle entryPointHandle)
        {
            BlobBuilder portablePdbBlob = new BlobBuilder();
            PortablePdbBuilder portablePdbBuilder = new PortablePdbBuilder(pdbBuilder, rowCounts, entryPointHandle);
            BlobContentId pdbContentId = portablePdbBuilder.Serialize(portablePdbBlob);
            // In case saving PDB to a file
            using FileStream fileStream = new FileStream("GeneratedHelloWorldEmbeddedSource.pdb", FileMode.Create, FileAccess.Write);
            portablePdbBlob.WriteContentTo(fileStream);

            DebugDirectoryBuilder debugDirectoryBuilder = new DebugDirectoryBuilder();
            debugDirectoryBuilder.AddCodeViewEntry("GeneratedHelloWorldEmbeddedSource.pdb", pdbContentId, portablePdbBuilder.FormatVersion);
            // In case embedded in PE:
            // debugDirectoryBuilder.AddEmbeddedPortablePdbEntry(portablePdbBlob, portablePdbBuilder.FormatVersion);
            return debugDirectoryBuilder;
        }
    }
}
