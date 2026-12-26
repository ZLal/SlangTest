
namespace SlangTest.Step6
{
    public class StepRunner : IStepRunner
    {
        public void Run()
        {
            int programNo = 0;
            string[] programStrs = GetProgramStrs();
            foreach (var programStr in programStrs)
            {
                Console.WriteLine("Running program " + ++programNo);
                
                RDParser parser = new RDParser(programStr);
                TModule module = parser.DoParse();

                string name = "Second";
                if (module.CreateExecutable(name))
                {
                    Console.WriteLine($"Created executable {name}.exe");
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
                ///////////////////////////////
                //
                //  Program to Generate Numbers from one to 100
                //  This Script can be used with Step 6 compiler only
                //
                // ---------------- Print from 1 to 100 
                NUMERIC I;
                I = 0;
                WHILE ( I <= 100 )
                  PRINTLINE I;
                  I = I + 1;
                WEND
                //----------------- Print all even numbers
                I=0;
                WHILE ( I <= 100 )

                   PRINTLINE I;

                   I = I + 2;
                WEND
                // ----------------- Testing String Comparison
                STRING s1;
                STRING s2;
                s1="Hello";
                s2="Hell"+"o";
                if ( s1 == s2 ) then
                   PRINTLINE " S1 and S2 are equal ";
                endif          
                IF !( s1 <> s2 )  then
                    PRINTLINE "Tested Logical Not" ;
                endif
                
                """
                ];
            return programs;
        }
    }
}
