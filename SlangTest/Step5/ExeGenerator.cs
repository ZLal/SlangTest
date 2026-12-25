using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SlangTest.Step5
{
    /// <summary>
    /// Structure
    /// Assembly > Module > Type > Method
    /// </summary>
    public class ExeGenerator
    {
        string name = string.Empty;
        TModule sourceProgram;
        public TypeBuilder TypeBuilder;
        AssemblyName assemblyName;
        PersistedAssemblyBuilder pab;

        public ExeGenerator(TModule p, string name)
        {
            sourceProgram = p;
            this.name = name;

            // Create a unique assembly name
            assemblyName = new AssemblyName("MyAssembly");

            // Create a metadata assembly builder
            pab = new PersistedAssemblyBuilder(assemblyName, typeof(object).Assembly);

            // Define a module
            var moduleBuilder = pab.DefineDynamicModule("DynamicModule1");

            // Define a Program type
            TypeBuilder = moduleBuilder.DefineType("Program", TypeAttributes.Public | TypeAttributes.Class);
        }

        public void Save()
        {
            // Get the Main method
            var methodBuilder = sourceProgram.GetEntryPoint("Main");

            // Create the type
            TypeBuilder.CreateType();

            MetadataBuilder metadataBuilder = pab.GenerateMetadata(out BlobBuilder ilStream, out _, out MetadataBuilder pdbBuilder);
            MethodDefinitionHandle entryPointHandle = MetadataTokens.MethodDefinitionHandle(methodBuilder.MetadataToken);
            DebugDirectoryBuilder debugDirectoryBuilder = GeneratePdb(assemblyName, pdbBuilder, metadataBuilder.GetRowCounts(), entryPointHandle);

            ManagedPEBuilder peBuilder = new ManagedPEBuilder(
                            header: new PEHeaderBuilder(imageCharacteristics: Characteristics.ExecutableImage, subsystem: Subsystem.WindowsCui),
                            metadataRootBuilder: new MetadataRootBuilder(metadataBuilder),
                            ilStream: ilStream,
                            debugDirectoryBuilder: debugDirectoryBuilder,
                            entryPoint: entryPointHandle);

            BlobBuilder peBlob = new();
            peBuilder.Serialize(peBlob);

            // Create the executable:
            using FileStream fileStream = new(name + ".exe", FileMode.Create, FileAccess.Write);
            peBlob.WriteContentTo(fileStream);
            fileStream.Flush();

            // Create runtime config
            string runtimeConfigText = """
                {
                  "runtimeOptions": {
                    "tfm": "net10.0",
                    "framework": {
                      "name": "Microsoft.NETCore.App",
                      "version": "10.0.0"
                    },
                    "configProperties": {
                      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false
                    }
                  }
                }
                """;
            File.WriteAllText(name + ".runtimeconfig.json", runtimeConfigText);

            Console.WriteLine($"Executable generated: {fileStream.Name}");
        }

        static DebugDirectoryBuilder GeneratePdb(AssemblyName assemblyName, MetadataBuilder pdbBuilder, ImmutableArray<int> rowCounts, MethodDefinitionHandle entryPointHandle)
        {
            BlobBuilder portablePdbBlob = new BlobBuilder();
            PortablePdbBuilder portablePdbBuilder = new PortablePdbBuilder(pdbBuilder, rowCounts, entryPointHandle);
            BlobContentId pdbContentId = portablePdbBuilder.Serialize(portablePdbBlob);
            // In case saving PDB to a file
            using FileStream fileStream = new FileStream(assemblyName.Name + "EmbeddedSource.pdb", FileMode.Create, FileAccess.Write);
            portablePdbBlob.WriteContentTo(fileStream);

            DebugDirectoryBuilder debugDirectoryBuilder = new DebugDirectoryBuilder();
            debugDirectoryBuilder.AddCodeViewEntry(assemblyName.Name + "EmbeddedSource.pdb", pdbContentId, portablePdbBuilder.FormatVersion);
            // In case embedded in PE:
            // debugDirectoryBuilder.AddEmbeddedPortablePdbEntry(portablePdbBlob, portablePdbBuilder.FormatVersion);
            return debugDirectoryBuilder;
        }
    }
}
