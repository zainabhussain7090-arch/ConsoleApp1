// See https://aka.ms/new-console-template for more information
using System;

class CombinedAssignments
{
    static void Main()
    {
        // =========================
        // Assignment 1 — Profile Summary
        // =========================
        Console.WriteLine("=== Assignment 1: Profile Summary ===");

        // Name input
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name. Exiting...");
            return;
        }

        // Age input
        Console.Write("Enter your age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0 || age > 120)
        {
            Console.WriteLine("Invalid age. Exiting...");
            return;
        }

        // City input
        Console.Write("Enter your city: ");
        string city = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Invalid city. Exiting...");
            return;
        }

        // Print labeled profile
        Console.WriteLine("\n--- Profile Summary ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"City: {city}");

        // Initials and greeting
        string[] nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string initials = "";
        foreach (string part in nameParts)
            initials += part[0];
        Console.WriteLine($"Initials: {initials}");
        Console.WriteLine($"Hello {name}, nice to meet you!\n");

        // =========================
        // Assignment 2 — Temperature Logger
        // =========================
        Console.WriteLine("=== Assignment 2: Temperature Logger ===");

        // Read number of temperature readings
        Console.Write("Enter number of temperature readings: ");
        if (!int.TryParse(Console.ReadLine(), out int N) || N <= 0)
        {
            Console.WriteLine("Invalid number. Exiting...");
            return;
        }

        int[] temps = new int[N];

        // Read N temperatures
        for (int i = 0; i < N; i++)
        {
            Console.Write($"Enter temperature #{i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out temps[i]))
            {
                Console.Write("Invalid input. Enter an integer: ");
            }
        }

        // Compute min, max, sum
        int tem = temps[0]; // minimum
        int max = temps[0];
        int sum = 0;

        for (int i = 0; i < N; i++)
        {
            if (temps[i] < tem) tem = temps[i];
            if (temps[i] > max) max = temps[i];
            sum += temps[i];
        }

        double avg = sum / (double)N;

        // Print results
        Console.WriteLine("\n--- Temperature Stats ---");
        Console.WriteLine("tem (min): " + tem);
        Console.WriteLine("Max Temp: " + max);
        Console.WriteLine("Average Temp: " + avg);

        // Print histogram
        Console.WriteLine("\nTemperature Histogram:");
        for (int i = 0; i < N; i++)
        {
            Console.Write(temps[i] + ": ");
            for (int j = 0; j < Math.Abs(temps[i]); j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
