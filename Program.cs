namespace SE2_lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringCalculator calculator = new StringCalculator();
            int result1 = calculator.Calculate("");
            int result2 = calculator.Calculate("5");
            int result3 = calculator.Calculate("3,4");
            int result4 = calculator.Calculate("5\n4");
            int result5 = calculator.Calculate("3,4,8");


            Console.WriteLine(result1);
            Console.WriteLine(result2);
            Console.WriteLine(result3);
            Console.WriteLine(result4);
            Console.WriteLine(result5);

            try
            {
                int result6 = calculator.Calculate("3,-4");
                Console.WriteLine(result6);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            int result7 = calculator.Calculate("2000,1002");
            Console.WriteLine(result7);

            int result8 = calculator.Calculate("//;\n1;2");
            Console.WriteLine(result8);

            int result9 = calculator.Calculate("//[***]\n1***2***3");
            Console.WriteLine(result9);

        }
            
    }
}
