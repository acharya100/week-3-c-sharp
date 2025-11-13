using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Tasks
{
    internal static class Task5_Loops
    {
        public static void RunAll()
        {
           
            Console.Write("Enter N for sum: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                int sum = 0;
                for (int i = 1; i <= n; i++) sum += i;
                Console.WriteLine($"Sum 1 to {n} = {sum}");
            }
            else Console.WriteLine("Invalid input.");

            
            Console.WriteLine("Numbers 1-20 (skip multiples of 4, stop at 15):");
            int num = 1;
            while (num <= 20)
            {
                if (num == 15) break;
                if (num % 4 == 0) { num++; continue; }
                Console.Write(num + " ");
                num++;
            }
            Console.WriteLine();

         
            int[] numbers = { 5, 10, 15, 20 };
            int total = 0;
            foreach (int x in numbers) total += x;
            Console.WriteLine($"Sum of array: {total}");
        }
    }
}
