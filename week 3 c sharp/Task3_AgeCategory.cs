using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Tasks
{
    internal static class Task3_AgeCategory
    {
        public static void CheckAge()
        {
            Console.Write("Enter your age: ");
            if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
            {
                Console.WriteLine("Invalid age.");
                return;
            }

            string result = age < 13 ? "Child"
                          : age <= 19 ? "Teenager"
                          : "Adult";

            Console.WriteLine(result);
        }
    }
}