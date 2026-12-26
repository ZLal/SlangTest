using System.Collections;
using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public abstract class PROC
    {
        public abstract SymbolInfo Execute(RUNTIME_CONTEXT context);
        public abstract bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context);
    }

    public class Procedure : PROC
    {
        public string Name { get; set; }
        public ArrayList Formals { get; set; } = null;
        public ArrayList Statements { get; set; } = null;
        public SymbolTable Locals { get; set; } = null;
        public SymbolInfo ReturnValue = null;
        public TypeInfo Type = TypeInfo.TYPE_ILLEGAL;

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            foreach (Stmt stmt in this.Statements)
            {
                stmt.Execute(context);
            }
            return null;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            foreach (Stmt stmt in this.Statements)
            {
                stmt.Compile(context);
            }
            context.ilGenerator.Emit(OpCodes.Ret);
            return true;
        }
    }
}
