using System;
using System.Linq;

namespace Linq
{
    internal class LinqArray
    {
        public static void Run()
        {
            string[] surnames = { "Smith", "White", "Johnson", "Wong", "Murray", "Berry", "Black", "Orange", "Musk" };

            bool allMoreThan3 = surnames.All(s => s.Length > 3);
            Console.WriteLine($"All surnames longer than 3 characters: {allMoreThan3}");

            bool allLengthRange = surnames.All(s => s.Length > 3 && s.Length < 10);
            Console.WriteLine($"All surnames with length >3 and <10: {allLengthRange}");

            bool anyStartsWithW = surnames.Any(s => s.StartsWith("W"));
            Console.WriteLine($"There is a surname starting with W: {anyStartsWithW}");

            bool anyEndsWithY = surnames.Any(s => s.EndsWith("Y"));
            Console.WriteLine($"There is a surname ending with Y: {anyEndsWithY}");

            bool contains_orange = surnames.Contains("Orange");
            Console.WriteLine($"There is a surname Orange: {contains_orange}");

            string first_length6 = surnames.FirstOrDefault(s => s.Length == 6);
            Console.WriteLine($"First surname with length 6 characters: {first_length6}");

            string lastLessThan15 = surnames.LastOrDefault(s => s.Length < 15);
            Console.WriteLine($"Last surname with length less than 15 characters: {lastLessThan15}");
        }
    }
}
