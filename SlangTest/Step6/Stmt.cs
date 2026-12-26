using System.Reflection;
using System.Reflection.Emit;

namespace SlangTest.Step6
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

    public class IfStatement : Stmt
    {
        public Exp expr { get; set; }
        public List<Stmt> TrueStmts { get; set; }
        public List<Stmt> FalseStmts { get; set; }

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            SymbolInfo evalExpr = expr.Evaluate(context);
            if (evalExpr == null || evalExpr.Type != TypeInfo.TYPE_BOOL)
                return null;

            if (evalExpr.bool_val == true)
            {
                foreach (Stmt stmt in TrueStmts)
                    stmt.Execute(context);
            }
            else if (FalseStmts != null)
            {
                foreach (Stmt stmt in FalseStmts)
                    stmt.Execute(context);
            }
            return null;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            Label trueLabel, falseLabel;

            trueLabel = context.ilGenerator.DefineLabel();
            falseLabel = context.ilGenerator.DefineLabel();

            expr.Compile(context);
            //
            // Check whether the top of the stack contain
            // 1 ( TRUE)
            context.ilGenerator.Emit(OpCodes.Ldc_I4, 1);
            context.ilGenerator.Emit(OpCodes.Ceq);

            //  if False , jump to false_label ...
            //  ie to else part
            context.ilGenerator.Emit(OpCodes.Brfalse, falseLabel);
            foreach (Stmt rst in TrueStmts)
            {
                rst.Compile(context);
            }
            // Once we have reached here...go
            // to True label...
            context.ilGenerator.Emit(OpCodes.Br, trueLabel);
            
            // Place a Label here...if the condition evaluates
            // to false , jump to this place..
            context.ilGenerator.MarkLabel(falseLabel);
            if (FalseStmts != null)
            {
                foreach (Stmt rst in FalseStmts)
                {
                    rst.Compile(context);
                }
            }
            //
            // Place a label here...to mark the end of the
            // IF statement
            context.ilGenerator.MarkLabel(trueLabel);
            return true;
        }
    }

    public class WhileStatement : Stmt
    {
        public Exp exp1 { get; set; }
        public List<Stmt> stmts { get; set; }

        public WhileStatement(Exp exp1, List<Stmt> stmts)
        {
            this.exp1 = exp1;
            this.stmts = stmts;
        }

        public override SymbolInfo Execute(RUNTIME_CONTEXT context)
        {
            Test:
            SymbolInfo evalExpr = exp1.Evaluate(context);
            if (evalExpr == null || evalExpr.Type != TypeInfo.TYPE_BOOL)
                return null;
            if (evalExpr.bool_val != true)
                return null;

            SymbolInfo tsp = null;
            foreach (Stmt stmt in stmts)
            {
                tsp = stmt.Execute(context);
                if (tsp != null)
                    return tsp;
            }
            goto Test;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            Label trueLabel, falseLabel;
            trueLabel = context.ilGenerator.DefineLabel();
            falseLabel = context.ilGenerator.DefineLabel();
            context.ilGenerator.MarkLabel(trueLabel);
            exp1.Compile(context);
            context.ilGenerator.Emit(OpCodes.Ldc_I4, 1);
            context.ilGenerator.Emit(OpCodes.Ceq);
            context.ilGenerator.Emit(OpCodes.Brfalse, falseLabel);
            foreach (Stmt stmt in stmts)
            {
                stmt.Compile(context);
            }
            context.ilGenerator.Emit(OpCodes.Br, trueLabel);
            context.ilGenerator.MarkLabel(falseLabel);
            return true;
        }
    }
}
