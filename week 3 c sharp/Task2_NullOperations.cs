using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Tasks
{
    internal static class Task2_NullOperations
    {
        public static void PerformNullChecks()
        {
            string? username = null;

            // Ternary
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Null-coalescing
            Console.WriteLine(username ?? "Username is not available");

            // Null-coalescing assignment
            username ??= "GuestUser";
            Console.WriteLine($"After assignment: {username}");
        }
    }
}
