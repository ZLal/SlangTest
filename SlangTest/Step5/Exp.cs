namespace SlangTest.Step5
{
    public abstract class Exp
    {
        public abstract SymbolInfo Evaluate(RUNTIME_CONTEXT cont);
        public abstract TypeInfo TypeCheck(COMPILATION_CONTEXT cont);
        public abstract TypeInfo get_type();

        public abstract bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context);
    }
}
