
using System;
using Week3Tasks;     

namespace OperatorApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
           
            Class1 op = new Class1();

            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);

            Console.WriteLine(); 

            // Task 2
            Task2_NullOperations.PerformNullChecks();
            Console.WriteLine();

            // Task 3 
            Task3_AgeCategory.CheckAge();
            Console.WriteLine();

            //  Task 4
            Task4_DayOfWeek.PrintDay();
            Console.WriteLine();

            // Task 5 
            Task5_Loops.RunAll();
            Console.WriteLine();

            // Task 6
            Task6_ExceptionHandling.RunAll();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}