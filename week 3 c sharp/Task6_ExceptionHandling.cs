using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Week3Tasks
{
    internal static class Task6_ExceptionHandling
    {
        public static void RunAll()
        {
            ConvertToInt();
            CheckPassword();
        }

        private static void ConvertToInt()
        {
            try
            {
                Console.Write("Enter a number: ");
                int value = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Converted: {value}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }
        }

        private static void CheckPassword()
        {
            Console.Write("Enter password: ");
            string? pwd = Console.ReadLine();

            try
            {
                if (string.IsNullOrEmpty(pwd) || pwd.Length < 6)
                    throw new Exception("Password must be at least 6 characters.");
                Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}