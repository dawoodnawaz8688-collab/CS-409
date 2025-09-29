using System;
using System.Collections.Generic;

namespace UnitConverterPro
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Unit Converter Pro ===");

            int? lastChoice = null;
            var conversionHistory = new Queue<string>(5);

            while (true)
            {
                DisplayMenu(lastChoice);

                string input = Console.ReadLine();
                int choice;

                // Handle Enter key to repeat last choice
                if (string.IsNullOrEmpty(input) && lastChoice.HasValue)
                {
                    choice = lastChoice.Value;
                    Console.WriteLine($"Repeating last choice: {choice}");
                }
                else if (input?.ToLower() == "history")
                {
                    DisplayHistory(conversionHistory);
                    continue;
                }
                else if (!int.TryParse(input, out choice) || choice < 1 || choice > 6)
                {
                    Console.WriteLine("Invalid choice. Please enter a number between 1-6 or 'history' to view past conversions.");
                    continue;
                }

                // Handle exit
                if (choice == 6)
                {
                    Console.WriteLine("Thank you for using Unit Converter Pro. Goodbye!");
                    break;
                }

                // Handle history display
                if (choice == 5)
                {
                    DisplayHistory(conversionHistory);
                    continue;
                }

                // Perform conversion
                if (PerformConversion(choice, conversionHistory))
                {
                    lastChoice = choice;
                }
            }
        }

        static void DisplayMenu(int? lastChoice)
        {
            Console.WriteLine("\n=== Conversion Menu ===");
            Console.WriteLine("1. Kilometers to Miles");
            Console.WriteLine("2. Kilograms to Pounds");
            Console.WriteLine("3. Celsius to Fahrenheit");
            Console.WriteLine("4. Meters to Feet");
            Console.WriteLine("5. View Conversion History");
            Console.WriteLine("6. Exit");

            if (lastChoice.HasValue)
            {
                Console.WriteLine($"[Enter] to repeat last choice ({lastChoice})");
            }

            Console.Write("Select an option (1-6) or type 'history': ");
        }

        static bool PerformConversion(int choice, Queue<string> history)
        {
            double value = ReadDouble("Enter value to convert: ");
            if (double.IsNaN(value)) return false;

            double result = 0;
            string conversionText = "";

            switch (choice)
            {
                case 1: // Kilometers to Miles
                    result = value * 0.621371;
                    conversionText = $"{value:F2} km = {result:F2} miles";
                    break;

                case 2: // Kilograms to Pounds
                    result = value * 2.20462;
                    conversionText = $"{value:F2} kg = {result:F2} lbs";
                    break;

                case 3: // Celsius to Fahrenheit
                    result = (value * 9.0 / 5.0) + 32;
                    conversionText = $"{value:F2} °C = {result:F2} °F";
                    break;

                case 4: // Meters to Feet
                    result = value * 3.28084;
                    conversionText = $"{value:F2} m = {result:F2} ft";
                    break;
            }

            Console.WriteLine($"Result: {conversionText}");

            // Add to history
            if (history.Count >= 5)
            {
                history.Dequeue();
            }
            history.Enqueue(conversionText);

            return true;
        }

        static double ReadDouble(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Invalid number. Please enter a valid numeric value.");
                return double.NaN;
            }

            return result;
        }

        static void DisplayHistory(Queue<string> history)
        {
            if (history.Count == 0)
            {
                Console.WriteLine("No conversion history available.");
                return;
            }

            Console.WriteLine("\n=== Last 5 Conversions ===");
            int count = 1;
            foreach (var conversion in history)
            {
                Console.WriteLine($"{count}. {conversion}");
                count++;
            }
        }
    }
}