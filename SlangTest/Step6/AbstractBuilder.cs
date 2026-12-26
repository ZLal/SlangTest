using System.Collections;

namespace SlangTest.Step6
{
    public class AbstractBuilder
    {
    }

    public class TModuleBuilder : AbstractBuilder
    {
        public List<Procedure> Procedures = new List<Procedure>();
        public ArrayList Prototypes = null;

        public bool Add(Procedure p)
        {
            Procedures.Add(p);
            return true;
        }

        public TModule GetProgram()
        {
            return new TModule(Procedures);
        }

        public Procedure GetProcedure(string name)
        {
            foreach (Procedure p in Procedures)
            {
                if (p.Name == name) return p;
            }
            return null;
        }
    }

    public class ProcedureBuilder : AbstractBuilder
    {
        public string ProcedureName = "";
        public COMPILATION_CONTEXT Context = null;
        ArrayList Formals = null;
        ArrayList Statements = new ArrayList();
        TypeInfo TypeInfo = TypeInfo.TYPE_ILLEGAL;

        public ProcedureBuilder(string name, COMPILATION_CONTEXT context)
        {
            ProcedureName = name;
            Context = context;
        }

        public bool AddLocal(SymbolInfo info)
        {
            Context.TABLE.Add(info);
            return true;
        }

        public TypeInfo TypeCheck(Exp exp)
        {
            return exp.TypeCheck(Context);
        }

        public void AddStatement(Stmt stmt)
            => Statements.Add(stmt);

        public SymbolInfo GetSymbol(string name)
            => Context.TABLE.Get(name);

        public bool CheckProto(string name) => true;

        public Procedure GetProcedure()
        {
            Procedure proc = new Procedure
            {
                Name = ProcedureName,
                Statements = Statements,
                Locals = Context.TABLE,
                Type = TypeInfo
            };
            return proc;
        }
    }
}
