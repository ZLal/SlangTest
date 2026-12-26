using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public class AssignmentStatement : Stmt
    {
        private Variable variable;
        private Exp expr;
        public AssignmentStatement(Variable var, Exp e)
        {
            variable = var;
            expr = e;
        }
        public AssignmentStatement(SymbolInfo sInfo, Exp e)
        {
            variable = new Variable(sInfo);
            expr = e;
        }

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            SymbolInfo symbolInfo = expr.Evaluate(context);
            context.TABLE.Assign(variable, symbolInfo);
            return null;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            if (!expr.Compile(context))
            {
                throw new Exception("Compilation in error string");
            }
            SymbolInfo symbolInfo = context.symbolTable.Get(variable.Name);
            LocalBuilder lb = context.GetLocal(symbolInfo.localPosition);
            context.ilGenerator.Emit(OpCodes.Stloc, lb);
            return true;
        }
    }
}
