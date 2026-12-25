
namespace SlangTest.Step5
{
    public class VariableDeclStatement(SymbolInfo info) : Stmt
    {
        Variable variable = null;

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            context.TABLE.Add(info);
            variable = new Variable(info);
            return info;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            Type type = info.Type switch
            {
                TypeInfo.TYPE_BOOL => typeof(bool),
                TypeInfo.TYPE_NUMERIC => typeof(double),
                _ => typeof(string)
            };

            int pos = context.DeclareLocal(type);
            info.localPosition = pos;

            context.symbolTable.Add(info);
            return true;
        }
    }
}
