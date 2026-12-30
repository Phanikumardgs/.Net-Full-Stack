using CourierManagement.Exceptions;
using CourierManagement.Models;
using CourierManagement.Services;

namespace CourierManagement.Utilities;

public static class InputHelper
{
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input == null)
            throw new EndOfStreamException();
        return input.Trim();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            string input = ReadText(prompt);
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("This field is required. Please try again.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            try
            {
                int value = int.Parse(ReadText(prompt));
                if (value < min || value > max)
                    throw new ArgumentException($"Enter a number from {min} to {max}.");
                return value;
            }
            catch (FormatException) { Console.WriteLine("Enter a valid whole number."); }
            catch (OverflowException) { Console.WriteLine("The number is too large."); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

    public static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            try
            {
                double value = double.Parse(ReadText(prompt));
                if (double.IsInfinity(value))
                    throw new OverflowException();
                if (!double.IsFinite(value) || value < min || value > max)
                    throw new ArgumentException($"Enter a number from {min} to {max}.");
                return value;
            }
            catch (FormatException) { Console.WriteLine("Enter a valid number."); }
            catch (OverflowException) { Console.WriteLine("The number is too large."); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

    public static decimal ReadMoney(string prompt)
    {
        while (true)
        {
            try
            {
                decimal value = decimal.Parse(ReadText(prompt));
                if (value < 0 || value > 1000000m)
                    throw new ArgumentException("Enter an amount from 0 to 1000000.");
                return value;
            }
            catch (FormatException) { Console.WriteLine("Enter a valid amount."); }
            catch (OverflowException) { Console.WriteLine("The amount is too large."); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

    public static double ReadWeight()
    {
        while (true)
        {
            try
            {
                double weight = double.Parse(ReadText("Enter Package Weight (kg): "));
                if (double.IsInfinity(weight))
                    throw new OverflowException();
                ShipmentService.ValidateWeight(weight);
                return weight;
            }
            catch (FormatException) { Console.WriteLine("Enter a valid numeric weight."); }
            catch (OverflowException) { Console.WriteLine("The weight is too large."); }
            catch (InvalidWeightException ex)
            {
                ShowError(ex);
                Console.WriteLine("Please enter a valid package weight.");
            }
        }
    }

    public static string ReadDestination(string source)
    {
        while (true)
        {
            try
            {
                string destination = ReadText("Enter Destination: ");
                ShipmentService.ValidateDestination(source, destination);
                return destination;
            }
            catch (InvalidDestinationException ex) { ShowError(ex); }
        }
    }

    public static PackageDimensions ReadDimensions()
    {
        double length = ReadDouble("Length (cm): ", 0.01, 10000);
        double width = ReadDouble("Width (cm): ", 0.01, 10000);
        double height = ReadDouble("Height (cm): ", 0.01, 10000);
        return new PackageDimensions(length, width, height);
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            string answer = ReadText(prompt).ToLowerInvariant();
            if (answer == "y" || answer == "yes")
                return true;
            if (answer == "n" || answer == "no")
                return false;
            Console.WriteLine("Enter y or n.");
        }
    }

    public static void ShowError(Exception ex)
    {
        Console.WriteLine($"Exception: {ex.GetType().Name}");
        Console.WriteLine($"Message: {ex.Message}");
    }
}
