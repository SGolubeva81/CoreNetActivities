using System;
using CSharp.Activity.Polymorphism;

Console.WriteLine("Activity6 - Shapes interactive console\n");

try
{
    while (true)
    {
        Console.WriteLine("Choose an option:");
        Console.WriteLine("1) Create Rectangle");
        Console.WriteLine("2) Create Circle");
        Console.WriteLine("3) Exit");
        Console.WriteLine("4) Test constructors for ArgumentException");
        Console.Write("Enter choice (1-4): ");

        var choice = Console.ReadLine()?.Trim();
        Console.WriteLine();

        if (string.Equals(choice, "3", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(choice, "exit", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }
        else if (choice == "4")
        {
            Console.WriteLine("Which constructor to test?");
            Console.WriteLine("1) Rectangle");
            Console.WriteLine("2) Circle");
            Console.Write("Enter choice (1-2): ");
            var testChoice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (testChoice == "1")
            {
                var length = ReadDouble("Enter rectangle length to test: ");
                var width = ReadDouble("Enter rectangle width to test: ");

                try
                {
                    var rect = new Rectangle(length, width);
                    Console.WriteLine("No ArgumentException thrown. Rectangle created successfully.");
                    rect.CalculateArea();
                    rect.CalculatePerimeter();
                    rect.Print();
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("ArgumentException thrown by Rectangle constructor.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Constructor threw unexpected exception: {ex.Message}");
                }
                Console.WriteLine();
            }
            else if (testChoice == "2")
            {
                var radius = ReadDouble("Enter circle radius to test: ");

                try
                {
                    var circle = new Circle(radius);
                    Console.WriteLine("No ArgumentException thrown. Circle created successfully.");
                    circle.CalculateArea();
                    circle.CalculatePerimeter();
                    circle.Print();
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("ArgumentException thrown by Circle constructor.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Constructor threw unexpected exception: {ex.Message}");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Invalid test choice.\n");
            }
        }

        if (choice == "1")
        {
            var length = ReadDouble("Enter rectangle length: ");
            var width = ReadDouble("Enter rectangle width: ");

            if (length < 0 || width < 0)
            {
                Console.WriteLine("Dimensions must be non-negative. Rectangle not created.\n");
                continue;
            }

            var rect = new Rectangle(length, width);
            rect.CalculateArea();
            rect.CalculatePerimeter();
            rect.Print();
            Console.WriteLine();
        }
        else if (choice == "2")
        {
            var radius = ReadDouble("Enter circle radius: ");

            if (radius < 0)
            {
                Console.WriteLine("Radius must be non-negative. Circle not created.\n");
                continue;
            }

            var circle = new Circle(radius);
            circle.CalculateArea();
            circle.CalculatePerimeter();
            circle.Print();
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Invalid choice. Try again.\n");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}

double ReadDouble(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Input is required.");
            continue;
        }

        if (double.TryParse(input, out var value))
        {
            return value;
        }

        Console.WriteLine("Invalid number. Please enter a valid numeric value.");
    }
}
