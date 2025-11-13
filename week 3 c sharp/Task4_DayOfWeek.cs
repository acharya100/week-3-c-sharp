using OperatorApp;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Week3Tasks
{
    internal static class Task4_DayOfWeek
    {
        public static void PrintDay()
        {
            Console.Write("Enter a number (1-7): ");
            if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 7)
            {
                Console.WriteLine("Invalid day number");
                return;
            }

            string dayName = day switch
            {
                1 => "Sunday",
                2 => "Monday",
                3 => "Tuesday",
                4 => "Wednesday",
                5 => "Thursday",
                6 => "Friday",
                7 => "Saturday",
                _ => "Invalid"
            };
            Console.WriteLine(dayName);
        }
    }
}

