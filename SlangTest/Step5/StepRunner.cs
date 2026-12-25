
namespace SlangTest.Step5
{
    public class StepRunner : IStepRunner
    {
        public void Run()
        {
            int programNo = 0;
            string[] programStrs = GetProgramStrs();
            programStrs = [programStrs[1]];
            foreach (var programStr in programStrs)
            {
                Console.WriteLine("Running program " + ++programNo);
                
                RDParser parser = new RDParser(programStr);
                TModule module = parser.DoParse();

                if (module.CreateExecutable("First"))
                {
                    Console.WriteLine("Created executable First.exe");
                }
                else
                {
                    Console.WriteLine("Failed to create executable");
                }
                
                Console.WriteLine();
                Console.WriteLine();
            }
            Console.WriteLine("Press enter to exit");
        }

        public static string[] GetProgramStrs()
        {
            string[] programs = [
                """
                ///////////////////////////////////
                //
                // A simple SLANG script
                //
                //    Sample #1
                //
                PRINTLINE "Hello World";
                
                """,
                """
                ///////////////////////////////////
                //
                // A simple SLANG script
                //
                //    Sample #2
                //
                NUMERIC a;   // Declare a Numeric variable
                a = 2*3+5* 30 + -(4*5+3);  // Assign 
                PRINTLINE a;  // Dump a 
                //----- String concatenation
                PRINT "Hello " + "World";
                //-------------- Write a new line
                PRINTLINE "";
                //-------------- string data type
                STRING c;
                c = "Hello ";  // assignment to string 
                //---------------- assignment and concatenation
                c = c + "World";
                PRINTLINE c;
                //-------------- boolean variable 
                BOOLEAN d;
                d= TRUE;
                PRINTLINE d;
                d= FALSE;
                PRINTLINE d;
                
                """,
                """
                //////////////////////////////////////
                //
                // A slang script to test unary expression
                //
                //
                //
                Numeric a ;
                a = -1 ;
                a = -a;
                Print a;
                """,
                """
                ///////////////////////
                //
                //
                //
                //
                //
                Numeric a;
                String b;
                a = ---1;
                PrintLine a*4 + 10;
                """
                ];
            return programs;
        }
    }
}
