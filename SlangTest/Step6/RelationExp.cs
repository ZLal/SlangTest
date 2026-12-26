
using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public class RelationExp : Exp
    {
        public RelationOperator op;
        public Exp exp1, exp2;
        TypeInfo typeInfo;
        TypeInfo opTypeInfo;

        public override SymbolInfo Evaluate(RUNTIME_CONTEXT cont)
        {
            SymbolInfo evalLeft = exp1.Evaluate(cont);
            SymbolInfo evalRight = exp2.Evaluate(cont);

            SymbolInfo retVal = new SymbolInfo();
            if (evalLeft.Type == TypeInfo.TYPE_NUMERIC && evalRight.Type == TypeInfo.TYPE_NUMERIC)
            {
                retVal.Type = TypeInfo.TYPE_BOOL;
                retVal.SymbolName = "";

                retVal.bool_val = op switch
                {
                    RelationOperator.TOK_EQ => evalLeft.dbl_val == evalRight.dbl_val,
                    RelationOperator.TOK_NEQ => evalLeft.dbl_val != evalRight.dbl_val,
                    RelationOperator.TOK_GT => evalLeft.dbl_val > evalRight.dbl_val,
                    RelationOperator.TOK_GTE => evalLeft.dbl_val >= evalRight.dbl_val,
                    RelationOperator.TOK_LT => evalLeft.dbl_val < evalRight.dbl_val,
                    RelationOperator.TOK_LTE => evalLeft.dbl_val <= evalRight.dbl_val,
                    _ => throw new NotImplementedException(),
                };

                return retVal;
            }
            else if (evalLeft.Type == TypeInfo.TYPE_STRING && evalRight.Type == TypeInfo.TYPE_STRING)
            {
                retVal.Type = TypeInfo.TYPE_BOOL;
                retVal.SymbolName = "";

                retVal.bool_val = op switch
                {
                    RelationOperator.TOK_EQ => String.Compare(evalLeft.str_val, evalRight.str_val) == 0,
                    RelationOperator.TOK_NEQ => String.Compare(evalLeft.str_val, evalRight.str_val) != 0,
                    _ => throw new InvalidOperationException(),
                };

                return retVal;
            }
            else if (evalLeft.Type == TypeInfo.TYPE_BOOL && evalRight.Type == TypeInfo.TYPE_BOOL)
            {
                retVal.Type = TypeInfo.TYPE_BOOL;
                retVal.SymbolName = "";

                retVal.bool_val = op switch
                {
                    RelationOperator.TOK_EQ => evalLeft.bool_val == evalRight.bool_val,
                    RelationOperator.TOK_NEQ => evalLeft.bool_val != evalRight.bool_val,
                    _ => throw new NotImplementedException(),
                };

                return retVal;
            }

            return null;
        }

        public override TypeInfo TypeCheck(COMPILATION_CONTEXT cont)
        {
            TypeInfo evalLeft = exp1.TypeCheck(cont);
            TypeInfo evalRight = exp2.TypeCheck(cont);

            if (evalLeft != evalRight)
            {
                throw new Exception("Wrong type in expression");
            }
            if (evalLeft == TypeInfo.TYPE_STRING
                && (!(op == RelationOperator.TOK_EQ || op == RelationOperator.TOK_NEQ)))
            {
                throw new Exception("Only == and != supported for string type");
            }
            if (evalLeft == TypeInfo.TYPE_BOOL
                && (!(op == RelationOperator.TOK_EQ || op == RelationOperator.TOK_NEQ)))
            {
                throw new Exception("Only == and != supported for boolean type");
            }

            opTypeInfo = evalLeft;
            typeInfo = TypeInfo.TYPE_BOOL;
            return typeInfo;
        }

        private bool CompileStringRelOp(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            exp1.Compile(context);
            exp2.Compile(context);

            Type[] str2 = [typeof(string), typeof(string)];

            context.ilGenerator.Emit(OpCodes.Call, typeof(string).GetMethod("Compare", str2));
            if (op == RelationOperator.TOK_EQ)
            {
                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
            }
            else
            {
                // This logic is bit convoluted...
                // String.Compare will give 0 , 1 or -1
                // First we will check whether the stack value
                // is zero..
                // This will put 1 on stack ..if value was zero
                // after string.Compare
                // Once again check against zero ...it is equivalent
                // to negation

                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
            }
            return true;
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            if (opTypeInfo == TypeInfo.TYPE_STRING)
            {
                return CompileStringRelOp(context);
            }

            exp1.Compile(context);
            exp2.Compile(context);

            if (op == RelationOperator.TOK_EQ)
                context.ilGenerator.Emit(OpCodes.Ceq);
            else if (op == RelationOperator.TOK_GT)
                context.ilGenerator.Emit(OpCodes.Cgt);
            else if (op == RelationOperator.TOK_LT)
                context.ilGenerator.Emit(OpCodes.Clt);
            else if (op == RelationOperator.TOK_NEQ)
            {
                // There is no IL instruction for !=
                // We check for the equivality of the 
                // top two values on the stack ...
                // This will put 0 ( FALSE ) or 1 (TRUE)
                // on the top of stack...
                // Load zero and check once again
                // Check == once again...
                context.ilGenerator.Emit(OpCodes.Ceq);
                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
            }
            else if (op == RelationOperator.TOK_GTE)
            {
                // There is no IL instruction for >=
                // We check for the <  of the 
                // top two values on the stack ...
                // This will put 0 ( FALSE ) or 1 (TRUE)
                // on the top of stack...
                // Load Zero and 
                // Check == once again...
                context.ilGenerator.Emit(OpCodes.Clt);
                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
            }
            else if (op == RelationOperator.TOK_LTE)
            {
                // There is no IL instruction for <=
                // We check for the >  of the 
                // top two values on the stack ...
                // This will put 0 ( FALSE ) or 1 (TRUE)
                // on the top of stack...
                // Load Zero and 
                // Check == once again...
                context.ilGenerator.Emit(OpCodes.Cgt);
                context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
                context.ilGenerator.Emit(OpCodes.Ceq);
            }
            return true;
        }

        public override TypeInfo get_type()
        {
            return typeInfo;
        }
    }
}
