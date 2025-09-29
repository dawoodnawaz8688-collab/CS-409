using System;

namespace PoliteGreeter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Polite Greeter ===");

            string firstName = GetValidName("Enter your first name: ");

            Console.Write("Enter your middle name (optional, press Enter to skip): ");
            string middleName = Console.ReadLine()?.Trim();

            string lastName = GetValidName("Enter your last name: ");

            string greeting = GenerateGreeting(firstName, lastName, middleName);
            Console.WriteLine(greeting);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static string GetValidName(string prompt)
        {
            string name;
            while (true)
            {
                Console.Write(prompt);
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Error: Input cannot be empty. Please try again.");
                }
                else
                {
                    break;
                }
            }

            return name.Trim();
        }

        static string GenerateGreeting(string firstName, string lastName, string middleName = null)
        {
            firstName = firstName.Trim();
            lastName = lastName.Trim();

            char firstInitial = char.ToUpperInvariant(firstName[0]);
            char lastInitial = char.ToUpperInvariant(lastName[0]);

            if (string.IsNullOrWhiteSpace(middleName))
            {
                return $"Hello, {firstName} {lastName} ({firstInitial}.{lastInitial}.)";
            }
            else
            {
                middleName = middleName.Trim();
                char middleInitial = char.ToUpperInvariant(middleName[0]);
                return $"Hello, {firstName} {middleName} {lastName} ({firstInitial}.{middleInitial}.{lastInitial}.)";
            }
        }
    }
}