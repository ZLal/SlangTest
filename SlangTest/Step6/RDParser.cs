
namespace SlangTest.Step6
{
    public class RDParser(string expr) : Lexer(expr)
    {
        Token CurrentToken;
        Token LastToken;

        public void GetNext()
        {
            CurrentToken = GetToken();
        }

        public TModule DoParse()
        {
            ProcedureBuilder procedureBuilder = new("Main", new COMPILATION_CONTEXT());
            List<Stmt> stmts = Parse(procedureBuilder);

            foreach (Stmt stmt in stmts)
            {
                procedureBuilder.AddStatement(stmt);
            }

            Procedure procedure = procedureBuilder.GetProcedure();

            TModuleBuilder moduleBuilder = new TModuleBuilder();
            moduleBuilder.Add(procedure);
            return moduleBuilder.GetProgram();
        }

        public List<Stmt> Parse(ProcedureBuilder procedureBuilder)
        {
            GetNext(); // Get next token

            return StatementList(procedureBuilder);
        }

        private List<Stmt> StatementList(ProcedureBuilder procedureBuilder)
        {
            List<Stmt> stmts = [];
            while (
                CurrentToken != Token.TOK_ELSE &&
                CurrentToken != Token.TOK_ENDIF &&
                CurrentToken != Token.TOK_WEND &&
                CurrentToken != Token.TOK_NULL
                )
            {
                Stmt stmt = Statement(procedureBuilder);
                if (stmt != null)
                {
                    stmts.Add(stmt);
                }
            }
            return stmts;
        }

        public Stmt Statement(ProcedureBuilder procedureBuilder)
        {
            Stmt retVal = null;
            switch (CurrentToken)
            {
                case Token.TOK_COMMENT:
                    GetNext();
                    break;
                case Token.TOK_VAR_BOOL:
                case Token.TOK_VAR_NUMBER:
                case Token.TOK_VAR_STRING:
                    retVal = ParseVariableDeclStatement(procedureBuilder);
                    GetNext();
                    break;
                case Token.TOK_PRINT:
                    retVal = ParsePrintStatement(procedureBuilder);
                    GetNext();
                    break;
                case Token.TOK_PRINTLN:
                    retVal = ParsePrintLnStatement(procedureBuilder);
                    GetNext();
                    break;
                case Token.TOK_UNQUOTED_STRING:
                    retVal = ParseAssigmentStatement(procedureBuilder);
                    GetNext();
                    break;
                case Token.TOK_IF:
                    retVal = ParseIfStatement(procedureBuilder);
                    GetNext();
                    break;
                case Token.TOK_WHILE:
                    retVal = ParseWhileStatement(procedureBuilder);
                    GetNext();
                    break;
                default:
                    throw new Exception("Invalid Statement");
            }
            return retVal;
        }

        public Stmt ParseVariableDeclStatement(ProcedureBuilder procedureBuilder)
        {

            //--- Save the Data type 
            Token tok = CurrentToken;
            // --- Skip to the next token , the token ought 
            // to be a Variable name ( UnQouted String )
            GetNext();
            if (CurrentToken == Token.TOK_UNQUOTED_STRING)
            {
                SymbolInfo symb = new()
                {
                    SymbolName = LastStr,
                    Type = tok switch
                    {
                        Token.TOK_VAR_BOOL => TypeInfo.TYPE_BOOL,
                        Token.TOK_VAR_NUMBER => TypeInfo.TYPE_NUMERIC,
                        _ => TypeInfo.TYPE_STRING
                    }
                };
                //symb.Type = (tok == Token.TOK_VAR_BOOL) ?
                //TypeInfo.TYPE_BOOL : (tok == Token.TOK_VAR_NUMBER) ?
                //TypeInfo.TYPE_NUMERIC : TypeInfo.TYPE_STRING;
                //---------- Skip to Expect the SemiColon

                GetNext();
                if (CurrentToken == Token.TOK_SEMI)
                {
                    // ----------- Add to the Symbol Table
                    // for type analysis 
                    procedureBuilder.Context.TABLE.Add(symb);
                    // --------- return the Object of type
                    // --------- VariableDeclStatement
                    // This will just store the Variable name
                    // to be looked up in the above table
                    return new VariableDeclStatement(symb);
                }
                else
                {
                    Console.WriteLine("; expected");
                    throw new Exception(", or ; expected");
                }
            }
            else
            {
                Console.WriteLine("invalid variable declaration");
                throw new Exception(", or ; expected");
            }
        }

        public Stmt ParseAssigmentStatement(ProcedureBuilder procedureBuilder)
        {
            string variable = LastStr;
            SymbolInfo symbol = procedureBuilder.Context.TABLE.Get(variable);
            if (symbol == null)
            {
                Console.WriteLine("Variable not found " + LastStr);
                throw new Exception("Variable not found");
            }
            
            GetNext();
            if (CurrentToken != Token.TOK_ASSIGN)
            {
                Console.WriteLine("= expected");
                throw new Exception("= expected");
            }
            
            GetNext();
            Exp exp = Expr(procedureBuilder);

            if (exp.TypeCheck(procedureBuilder.Context) != symbol.Type)
            {
                throw new Exception("Type mismatch in assigment");
            }

            if (CurrentToken != Token.TOK_SEMI)
            {
                Console.WriteLine("; expected");
                throw new Exception("; expected");
            }
            return new AssignmentStatement(symbol, exp);
        }

        public Stmt ParsePrintStatement(ProcedureBuilder procedureBuilder)
        {
            GetNext();
            Exp expr = Expr(procedureBuilder);
            expr.TypeCheck(procedureBuilder.Context);
            if (CurrentToken != Token.TOK_SEMI)
            {
                throw new Exception("; is excepted");
            }
            return new PrintStatement(expr);
        }
        //public Stmt ParsePrintStatement(COMPILATION_CONTEXT context)
        //{
        //    GetNext();
        //    Exp expr = Expr(context);
        //    if (CurrentToken != Token.TOK_SEMI)
        //    {
        //        throw new Exception("; is excepted");
        //    }
        //    return new PrintStatement(expr);
        //}

        public Stmt ParsePrintLnStatement(ProcedureBuilder procedureBuilder)
        {
            GetNext();
            Exp expr = Expr(procedureBuilder);
            if (CurrentToken != Token.TOK_SEMI)
            {
                throw new Exception("; is excepted");
            }
            return new PrintLineStatement(expr);
        }

        public Exp CallExpr(ProcedureBuilder procedureBuilder)
        {
            CurrentToken = GetToken();
            return Expr(procedureBuilder);
        }

        public Exp Expr(ProcedureBuilder procedureBuilder)
        {
            Token ltoken;
            Exp retValue = Term(procedureBuilder);
            while (CurrentToken == Token.TOK_PLUS || CurrentToken == Token.TOK_SUB)
            {
                ltoken = CurrentToken;
                CurrentToken = GetToken();
                Exp el = Expr(procedureBuilder);
                retValue = ltoken == Token.TOK_PLUS ?
                    new BinaryPlus(retValue, el) :
                    new BinaryMinus(retValue, el);
            }
            return retValue;
        }

        public Exp Term(ProcedureBuilder procedureBuilder)
        {
            Token ltoken;
            Exp retValue = Factor(procedureBuilder);
            while (CurrentToken == Token.TOK_MUL || CurrentToken == Token.TOK_DIV)
            {
                ltoken = CurrentToken;
                CurrentToken = GetToken();
                Exp el = Term(procedureBuilder);
                retValue = ltoken == Token.TOK_MUL ?
                    new BinaryMul(retValue, el) :
                    new BinaryDiv(retValue, el);
            }
            return retValue;
        }

        public Exp Factor(ProcedureBuilder procedureBuilder)
        {
            Token ltoken;
            Exp RetValue = null;
            if (CurrentToken == Token.TOK_NUMERIC)
            {
                RetValue = new NumericConstant(GetNumber());
                CurrentToken = GetToken();
            }
            else if (CurrentToken == Token.TOK_STRING)
            {
                RetValue = new StringConstant(LastStr);
                CurrentToken = GetToken();
            }
            else if (CurrentToken == Token.TOK_BOOL_TRUE || CurrentToken == Token.TOK_BOOL_FALSE)
            {
                RetValue = new BooleanConstant(CurrentToken == Token.TOK_BOOL_TRUE);
                CurrentToken = GetToken();
            }
            else if (CurrentToken == Token.TOK_OPAREN)
            {
                CurrentToken = GetToken();
                RetValue = BExpr(procedureBuilder);
                if (CurrentToken != Token.TOK_CPAREN)
                {
                    Console.WriteLine("Missing Closing Parenthesis\n");
                    throw new Exception();
                }
                CurrentToken = GetToken();
            }
            else if (CurrentToken == Token.TOK_PLUS || CurrentToken == Token.TOK_SUB)
            {
                ltoken = CurrentToken;
                CurrentToken = GetToken();
                RetValue = Factor(procedureBuilder);
                RetValue = ltoken == Token.TOK_PLUS ?
                    new UnaryPlus(RetValue) :
                    new UnaryMinus(RetValue);
            }
            else if (CurrentToken == Token.TOK_NOT)
            {
                ltoken = CurrentToken;
                CurrentToken = GetToken();
                RetValue = Factor(procedureBuilder);
                RetValue = new LogicalNot(RetValue);
            }
            else if (CurrentToken == Token.TOK_UNQUOTED_STRING)
            {
                SymbolInfo symbol = procedureBuilder.Context.TABLE.Get(LastStr)
                    ?? throw new Exception("Undefined symbol");
                GetNext();
                RetValue = new Variable(symbol);
            }
            else
            {
                Console.WriteLine("Illegal Token");
                throw new Exception();
            }
            return RetValue;
        }

        public Stmt ParseIfStatement(ProcedureBuilder procedureBuilder)
        {
            GetNext();
            List<Stmt> trueStmts;
            List<Stmt> falseStmts = null;
            Exp exp = BExpr(procedureBuilder);
            if (procedureBuilder.TypeCheck(exp) != TypeInfo.TYPE_BOOL)
                throw new Exception("Expects a boolean expression");
            if (CurrentToken != Token.TOK_THEN)
                throw new Exception("Then expected");

            GetNext();
            trueStmts = StatementList(procedureBuilder);
            if (CurrentToken == Token.TOK_ENDIF)
            {
                return new IfStatement() { expr = exp, TrueStmts = trueStmts, FalseStmts = falseStmts };
            }
            if (CurrentToken != Token.TOK_ELSE)
            {
                throw new Exception("ELSE expected");
            }

            GetNext();
            falseStmts = StatementList(procedureBuilder);
            if (CurrentToken != Token.TOK_ENDIF)
                throw new Exception("ENDIF Expected");

            return new IfStatement() { expr = exp, TrueStmts = trueStmts, FalseStmts = falseStmts };
        }

        public Stmt ParseWhileStatement(ProcedureBuilder procedureBuilder)
        {
            GetNext();
            Exp exp = BExpr(procedureBuilder);
            if (procedureBuilder.TypeCheck(exp) != TypeInfo.TYPE_BOOL)
                throw new Exception("Expects a boolean expression");
            List<Stmt> body = StatementList(procedureBuilder);
            if (CurrentToken != Token.TOK_WEND)
                throw new Exception("Wend Expected");
            return new WhileStatement(exp, body);
        }

        public Exp BExpr(ProcedureBuilder pb)
        {
            Token l_token;
            Exp RetValue = LExpr(pb);
            while (CurrentToken == Token.TOK_AND || CurrentToken == Token.TOK_OR)
            {
                l_token = CurrentToken;
                //CurrentToken = GetNext();
                GetNext();
                Exp e2 = LExpr(pb);
                RetValue = new LogicalExp() { op = l_token, exp1 = RetValue, exp2 = e2 };
            }
            return RetValue;
        }

        public Exp LExpr(ProcedureBuilder pb)
        {
            Token l_token;
            Exp RetValue = Expr(pb);
            while (CurrentToken == Token.TOK_GT ||
                    CurrentToken == Token.TOK_LT ||
                    CurrentToken == Token.TOK_GTE ||
                    CurrentToken == Token.TOK_LTE ||
                    CurrentToken == Token.TOK_NEQ ||
                    CurrentToken == Token.TOK_EQ)
            {
                l_token = CurrentToken;
                //CurrentToken = GetNext();
                GetNext();
                Exp e2 = Expr(pb);
                RelationOperator relop = GetRelOp(l_token);
                RetValue = new RelationExp() { op = relop, exp1 = RetValue, exp2 = e2 };
            }
            return RetValue;
        }

        private static RelationOperator GetRelOp(Token tok)
        {
            return tok switch
            {
                Token.TOK_EQ => RelationOperator.TOK_EQ,
                Token.TOK_NEQ => RelationOperator.TOK_NEQ,
                Token.TOK_GT => RelationOperator.TOK_GT,
                Token.TOK_GTE => RelationOperator.TOK_GTE,
                Token.TOK_LT => RelationOperator.TOK_LT,
                Token.TOK_LTE => RelationOperator.TOK_LTE,
                _ => throw new NotImplementedException()
            };
        }
    }
}
