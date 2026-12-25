using System.Collections;
using System.Reflection.Emit;

namespace SlangTest.Step5
{
    public abstract class CompilationUnit
    {
        public abstract SymbolInfo Execute(RUNTIME_CONTEXT context);
        public abstract bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context);
    }

    public class TModule : CompilationUnit
    {
        public List<Procedure> Procedures = null;
        public ArrayList CompiledProcedures = null;
        public ExeGenerator exeGenerator = null;

        public TModule(List<Procedure> procedures)
        {
            Procedures = procedures;
        }

        public bool CreateExecutable(string name)
        {
            exeGenerator = new ExeGenerator(this, name);
            Compile(null);
            exeGenerator.Save();
            return true;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            CompiledProcedures = new ArrayList();
            foreach (var proc in Procedures)
            {
                DNET_EXECUTABLE_GENERATION_CONTEXT con = new DNET_EXECUTABLE_GENERATION_CONTEXT(this, proc, exeGenerator.TypeBuilder);
                CompiledProcedures.Add(con);
                proc.Compile(con);
            }
            return true;
        }

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            Procedure p = Find("Main");
            if (p != null)
            {
                return p.Execute(context);
            }
            return null;
        }

        public MethodBuilder GetEntryPoint(string functionName)
        {
            foreach (DNET_EXECUTABLE_GENERATION_CONTEXT u in CompiledProcedures)
            {
                if (u.MethodName.Equals(functionName))
                {
                    return u.MethodHandle;
                }
            }
            return null;
        }

        public Procedure Find(string str)
        {
            foreach (Procedure p in Procedures)
            {
                string pName = p.Name;
                if (pName.ToUpper().CompareTo(str.ToUpper()) == 0)
                    return p;
            }
            return null;
        }
    }
}
