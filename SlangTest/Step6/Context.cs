
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public class RUNTIME_CONTEXT
    {
        /// <summary>
        ///    Symbol Table for this context
        /// </summary>
        private SymbolTable m_dt;

        /// <summary>
        ///    Create an instance of Symbol Table
        /// </summary>
        public RUNTIME_CONTEXT()
        {
            m_dt = new SymbolTable();

        }

        /// <summary>
        ///    Property to retrieve Table
        /// </summary>
        public SymbolTable TABLE
        {
            get
            {
                return m_dt;
            }
            set
            {
                m_dt = value;
            }
        }
    }

    public class COMPILATION_CONTEXT
    {
        /// <summary>
        ///    Symbol Table for this context
        /// </summary>
        private SymbolTable m_dt;
        /// <summary>
        ///    Create an instance of Symbol Table
        /// </summary>
        public COMPILATION_CONTEXT()
        {
            m_dt = new SymbolTable();
        }
        /// <summary>
        ///    Property to retrieve Table
        /// </summary>
        public SymbolTable TABLE
        {
            get
            {
                return m_dt;
            }
            set
            {
                m_dt = value;
            }
        }
    }

    public class DNET_EXECUTABLE_GENERATION_CONTEXT
    {
        public ILGenerator ilGenerator;
        ArrayList variables = new ArrayList();
        public SymbolTable symbolTable = new SymbolTable();
        MethodBuilder methodBuilder = null;
        TypeBuilder typeBuilder = null;
        Procedure procedure = null;
        TModule program = null;

        public string MethodName
        {
            get
            {
                return procedure.Name;
            }
        }

        public MethodBuilder MethodHandle
        {
            get
            {
                return methodBuilder;
            }
        }

        public DNET_EXECUTABLE_GENERATION_CONTEXT(TModule program, Procedure procedure, TypeBuilder typeBuilder)
        {
            this.procedure = procedure;
            this.program = program;
            this.typeBuilder = typeBuilder;

            Type[] types = null;
            Type retType = null;
            methodBuilder = this.typeBuilder.DefineMethod("Main", MethodAttributes.Public | MethodAttributes.Static, retType, types);
            ilGenerator = methodBuilder.GetILGenerator();
        }

        public int DeclareLocal(Type type)
        {
            LocalBuilder localBuilder = ilGenerator.DeclareLocal(type);
            return variables.Add(localBuilder);
        }

        public LocalBuilder GetLocal(int s)
        {
            return variables[s] as LocalBuilder;
        }
    }
}
