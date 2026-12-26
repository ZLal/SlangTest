
namespace SlangTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting");

            int stepNo = 6;

            IStepRunner runner = stepNo switch
            {
                1 => new Step1.StepRunner(),
                2 => new Step2.StepRunner(),
                3 => new Step3.StepRunner(),
                4 => new Step4.StepRunner(),
                5 => new Step5.StepRunner(),
                6 => new Step6.StepRunner(),
                _ => throw new NotImplementedException()
            };
            runner.Run();

            Console.WriteLine("Press enter to exit");
        }
    }
}
