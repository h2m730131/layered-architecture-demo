using System;
using Business;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBmi bmi = new StandardBmi();

            while (true)
            {
                Console.Write("Enter height (inches), or enter `q` to quit: ");
                var input = Console.ReadLine();
                // input q to quit
                if (input == "q")
                {
                    break;
                }
                var height = double.Parse(input);

                Console.Write("Enter weight (pounds): ");
                var weight = double.Parse(Console.ReadLine());

                var result = bmi.Calculate(height, weight);
                Console.WriteLine($"BMI: {result}");
            }
        }
    }
}