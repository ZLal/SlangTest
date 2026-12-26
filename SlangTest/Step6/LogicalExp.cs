
using System.Reflection.Emit;

namespace SlangTest.Step6
{
    public class LogicalExp : Exp
    {
        public Token op;
        public Exp exp1, exp2;
        public TypeInfo type;

        public override TypeInfo TypeCheck(COMPILATION_CONTEXT cont)
        {
            TypeInfo evalLeft = exp1.TypeCheck(cont);
            TypeInfo evalRight = exp2.TypeCheck(cont);

            if (evalLeft == evalRight && evalLeft == TypeInfo.TYPE_BOOL)
            {
                type = TypeInfo.TYPE_BOOL;
                return type;
            }
            else
            {
                throw new Exception("Wrong type in expression");
            }
        }

        public override SymbolInfo Evaluate(RUNTIME_CONTEXT cont)
        {
            SymbolInfo evalLeft = exp1.Evaluate(cont);
            SymbolInfo evalRight = exp2.Evaluate(cont);

            if (evalLeft.Type == TypeInfo.TYPE_BOOL && evalRight.Type == TypeInfo.TYPE_BOOL)
            {
                SymbolInfo retVal = new()
                {
                    Type = TypeInfo.TYPE_BOOL,
                    SymbolName = ""
                };

                if (op == Token.TOK_AND)
                    retVal.bool_val = (evalLeft.bool_val && evalRight.bool_val);
                else if (op == Token.TOK_OR)
                    retVal.bool_val = (evalLeft.bool_val || evalRight.bool_val);
                else
                    throw new NotImplementedException("Only And or Or Operations are supported");

                return retVal;
            }
            else throw new Exception("Unable to evaluvate non bool expressions");
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            exp1.Compile(context);
            exp2.Compile(context);
            if (op == Token.TOK_AND)
                context.ilGenerator.Emit(OpCodes.And);
            else if (op == Token.TOK_OR)
                context.ilGenerator.Emit(OpCodes.Or);

            return true;
        }

        public override TypeInfo get_type()
        {
            return type;
        }
    }

    public class LogicalNot : Exp
    {
        Exp exp1;
        TypeInfo type;

        public LogicalNot(Exp exp1)
        {
            this.exp1 = exp1;
        }

        public override TypeInfo TypeCheck(COMPILATION_CONTEXT cont)
        {
            TypeInfo evalLeft = exp1.TypeCheck(cont);

            if (evalLeft == TypeInfo.TYPE_BOOL)
            {
                type = TypeInfo.TYPE_BOOL;
                return type;
            }
            else
            {
                throw new Exception("Wrong type in expression");
            }
        }

        public override SymbolInfo Evaluate(RUNTIME_CONTEXT cont)
        {
            SymbolInfo evalLeft = exp1.Evaluate(cont);

            if (evalLeft.Type == TypeInfo.TYPE_BOOL)
            {
                SymbolInfo retVal = new()
                {
                    Type = TypeInfo.TYPE_BOOL,
                    SymbolName = "",
                    bool_val = evalLeft.bool_val
                };

                return retVal;
            }
            else throw new Exception("Unable to evaluvate non bool expressions");
        }

        public override bool Compile(DNET_EXECUTABLE_GENERATION_CONTEXT context)
        {
            exp1.Compile(context);

            // Check whether top of the stack is 1 ( TRUE )
            // Check Whether the previous operation was successful
            // Functionally equivalent to Logical Not
            //
            // Case Top of Stack is 1 (TRUE )
            // -----------------------------
            // Top of Stack =>    [ 1 ]
            // LDC_I4 =>  [ 1 1 ] 
            // CEQ    =>  [ 1 ]
            // LDC_I4 =>  [ 1 0 ]
            // CEQ    =>  [ 0 ]
            //
            // Case Top of Stack is 0 (FALSE)
            // ----------------------------
            // Top of Stack =>    [ 0 ]
            // LDC_I4 =>  [ 0 1 ] 
            // CEQ    =>  [ 0 ]
            // LDC_I4 =>  [ 0 0 ]
            // CEQ    =>  [ 1 ]
            context.ilGenerator.Emit(OpCodes.Ldc_I4, 1);
            context.ilGenerator.Emit(OpCodes.Ceq);
            context.ilGenerator.Emit(OpCodes.Ldc_I4, 0);
            context.ilGenerator.Emit(OpCodes.Ceq);

            return true;
        }

        public override TypeInfo get_type()
        {
            return type;
        }
    }
}
