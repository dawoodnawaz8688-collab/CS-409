using System;

namespace FlexibleStats
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Flexible Stats Calculator ===");
            Console.WriteLine("Enter whole numbers (one per line)");
            Console.WriteLine("Press Enter on an empty line to finish\n");

            int count = 0;
            int sum = 0;
            int min = 0;
            int max = 0;
            bool firstNumber = true;

            while (true)
            {
                Console.Write("Enter a number (or press Enter to finish): ");
                string input = Console.ReadLine();

                // Check for empty line to exit
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                // Try to parse the input
                if (int.TryParse(input, out int number))
                {
                    count++;
                    sum += number;

                    // Handle first number specially for min/max
                    if (firstNumber)
                    {
                        min = number;
                        max = number;
                        firstNumber = false;
                    }
                    else
                    {
                        if (number < min) min = number;
                        if (number > max) max = number;
                    }

                    Console.WriteLine($"Added: {number}");
                }
                else
                {
                    Console.WriteLine("Error: Please enter a valid whole number.");
                }
            }

            // Display results if we have any numbers
            if (count > 0)
            {
                double average = sum / (double)count;

                Console.WriteLine("\n=== Statistics ===");
                Console.WriteLine($"Count: {count}");
                Console.WriteLine($"Sum: {sum}");
                Console.WriteLine($"Min: {min}");
                Console.WriteLine($"Max: {max}");
                Console.WriteLine($"Average: {average:F2}");
            }
            else
            {
                Console.WriteLine("\nNo numbers were entered.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}