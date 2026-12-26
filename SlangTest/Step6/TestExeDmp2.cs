using System.Reflection;
using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public class TestExeDmp2
    {
        public static void TestMain()
        {
            // Create a dynamic assembly and module
            AssemblyName asmName = new AssemblyName("MyEmittedApp");
            AssemblyBuilder asmBuilder = AssemblyBuilder.DefineDynamicAssembly(
                asmName, AssemblyBuilderAccess.RunAndCollect // .NET 6 can't directly save
            );

            ModuleBuilder modBuilder = asmBuilder.DefineDynamicModule("MainModule");

            // Define a Program type
            TypeBuilder typeBuilder = modBuilder.DefineType("Program", TypeAttributes.Public | TypeAttributes.Class);

            // Define Main method
            MethodBuilder mainMethod = typeBuilder.DefineMethod(
                "Main",
                MethodAttributes.Public | MethodAttributes.Static,
                typeof(void),
                Type.EmptyTypes
            );

            // Emit IL for: Console.WriteLine("Hello from emitted IL!");
            ILGenerator il = mainMethod.GetILGenerator();
            il.Emit(OpCodes.Ldstr, "Hello from emitted IL!");
            il.Emit(OpCodes.Call, typeof(Console).GetMethod("WriteLine", new[] { typeof(string) }));
            il.Emit(OpCodes.Ret);

            // Create the type
            Type programType = typeBuilder.CreateType();

            // Invoke Main
            programType.GetMethod("Main").Invoke(null, null);
        }
    }
}
