
using System.Reflection;
using System.Reflection.Emit;

namespace SlangTest.Step5
{
    public abstract class Stmt
    {
        public abstract SymbolInfo Execute(RUNTIME_CONTEXT context);
        public abstract bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context);
    }

    public class PrintStatement(Exp expr) : Stmt
    {
        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            SymbolInfo result = expr.Evaluate(context);
            string dataStr = result.Type switch
            {
                TypeInfo.TYPE_NUMERIC => result.dbl_val.ToString(),
                TypeInfo.TYPE_BOOL => result.bool_val.ToString(),
                TypeInfo.TYPE_STRING => result.str_val,
                _ => throw new Exception("Invalid type"),
            };
            Console.Write(dataStr);
            return result;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            expr.Compile(context);

            Type typ = Type.GetType("System.Console");
            Type[] parameters = new Type[1];

            TypeInfo tData = expr.get_type();
            if (tData == TypeInfo.TYPE_STRING)
                parameters[0] = typeof(string);
            else if (tData == TypeInfo.TYPE_NUMERIC)
                parameters[0] = typeof(double);
            else
                parameters[0] = typeof(bool);
            context.ilGenerator.Emit(OpCodes.Call, typ.GetMethod("Write", parameters));
            return true;
        }
    }

    public class PrintLineStatement(Exp expr) : Stmt
    {
        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            SymbolInfo result = expr.Evaluate(context);
            string dataStr = result.Type switch
            {
                TypeInfo.TYPE_NUMERIC => result.dbl_val.ToString(),
                TypeInfo.TYPE_BOOL => result.bool_val.ToString(),
                TypeInfo.TYPE_STRING => result.str_val,
                _ => throw new Exception("Invalid type"),
            };
            Console.WriteLine(dataStr);
            return result;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            expr.Compile(context);

            //Type typ = Type.GetType("System.Console")
            //    ?? throw new NullReferenceException("Failed to load System.Console");

            Type typ = typeof(Console);

            Type[] parameters = new Type[1];
            TypeInfo tData = expr.get_type();
            if (tData == TypeInfo.TYPE_STRING)
                parameters[0] = typeof(string);
            else if (tData == TypeInfo.TYPE_NUMERIC)
                parameters[0] = typeof(double);
            else
                parameters[0] = typeof(bool);

            MethodInfo methodInfo = typ.GetMethod("WriteLine", parameters)
                ?? throw new NullReferenceException("Failed to load Writeline in System.Console");
            context.ilGenerator.Emit(OpCodes.Call, methodInfo);

            return true;
        }
    }
}
