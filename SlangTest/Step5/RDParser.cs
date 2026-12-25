
namespace SlangTest.Step5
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
            ProcedureBuilder procedureBuilder = new ProcedureBuilder("Main", new COMPILATION_CONTEXT());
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
            List<Stmt> stmts = new List<Stmt>();
            while (CurrentToken != Token.TOK_NULL)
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
                SymbolInfo symb = new SymbolInfo();
                symb.SymbolName = LastStr;
                symb.Type = tok switch
                {
                    Token.TOK_VAR_BOOL => TypeInfo.TYPE_BOOL,
                    Token.TOK_VAR_NUMBER => TypeInfo.TYPE_NUMERIC,
                    _ => TypeInfo.TYPE_STRING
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
                RetValue = Expr(procedureBuilder);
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
            else if (CurrentToken == Token.TOK_UNQUOTED_STRING)
            {
                SymbolInfo symbol = procedureBuilder.Context.TABLE.Get(LastStr);
                if (symbol == null)
                {
                    throw new Exception("Undefined symbol");
                }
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
    }
}
