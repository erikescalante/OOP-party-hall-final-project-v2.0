using System.Globalization;
using PartyHallProject.Exceptions;

namespace PartyHallProject.UI;

public static class ConsoleHelper
{
    public static void WriteHeader(string title)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"========== {title} ==========");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {message}");
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause(string message = "Press any key to continue...")
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(message);
        Console.ResetColor();
        Console.ReadKey(true);
    }

    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(input))
                return input;

            WriteError("This field cannot be empty. Please try again.");
        }
    }

    public static string ReadOptionalString(string prompt, string currentValue)
    {
        Console.Write($"{prompt} [{currentValue}]: ");
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        return string.IsNullOrWhiteSpace(input) ? currentValue : input;
    }

    public static string ReadDni(string prompt, string? currentValue = null)
    {
        while (true)
        {
            string label = currentValue is null ? prompt : $"{prompt} [{currentValue}]";
            Console.Write($"{label}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (currentValue is not null && string.IsNullOrWhiteSpace(input))
                return currentValue;

            if (!string.IsNullOrWhiteSpace(input) && input.Length <= 8 && input.All(char.IsDigit))
                return input;

            WriteError("DNI must be a numeric value of up to 8 digits.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min = 0m, decimal? currentValue = null)
    {
        while (true)
        {
            string label = currentValue is null ? prompt : $"{prompt} [{currentValue:N2}]";
            Console.Write($"{label}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (currentValue is not null && string.IsNullOrWhiteSpace(input))
                return currentValue.Value;

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) && value >= min)
                return value;

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value) && value >= min)
                return value;

            WriteError($"Please enter a valid number greater than or equal to {min:N2}.");
        }
    }

    public static int ReadInt(string prompt, int min = 1, int max = int.MaxValue, int? currentValue = null)
    {
        while (true)
        {
            string label = currentValue is null ? prompt : $"{prompt} [{currentValue}]";
            Console.Write($"{label}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (currentValue is not null && string.IsNullOrWhiteSpace(input))
                return currentValue.Value;

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            string rangeText = max == int.MaxValue ? $"at least {min}" : $"between {min} and {max}";
            WriteError($"Please enter a valid integer {rangeText}.");
        }
    }

    public static DateOnly ReadDate(string prompt, DateOnly? currentValue = null)
    {
        while (true)
        {
            string label = currentValue is null
                ? $"{prompt} (yyyy-MM-dd)"
                : $"{prompt} (yyyy-MM-dd) [{currentValue:yyyy-MM-dd}]";
            Console.Write($"{label}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (currentValue is not null && string.IsNullOrWhiteSpace(input))
                return currentValue.Value;

            if (DateOnly.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                return date;

            WriteError("Invalid date format. Please use yyyy-MM-dd (e.g. 2027-05-15).");
        }
    }

    public static TimeOnly ReadTime(string prompt, TimeOnly? currentValue = null)
    {
        while (true)
        {
            string label = currentValue is null
                ? $"{prompt} (HH:mm)"
                : $"{prompt} (HH:mm) [{currentValue:HH:mm}]";
            Console.Write($"{label}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (currentValue is not null && string.IsNullOrWhiteSpace(input))
                return currentValue.Value;

            if (TimeOnly.TryParseExact(input, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly time))
                return time;

            WriteError("Invalid time format. Please use 24-hour HH:mm (e.g. 20:30).");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;

            if (input is "y" or "yes") return true;
            if (input is "n" or "no") return false;

            WriteError("Please enter 'y' or 'n'.");
        }
    }

    public static void RunSafely(Action action)
    {
        try
        {
            action();
        }
        catch (DateAlreadyBookedException ex)
        {
            WriteError($"Date conflict: {ex.Message}");
        }
        catch (EntityNotFoundException ex)
        {
            WriteError(ex.Message);
        }
        catch (DuplicateEntityException ex)
        {
            WriteError(ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            WriteError(ex.Message);
        }
        catch (VenueException ex)
        {
            WriteError(ex.Message);
        }
        catch (ArgumentException ex)
        {
            WriteError(ex.Message);
        }
        catch (Exception ex)
        {
            WriteError($"Unexpected error: {ex.Message}");
        }
    }
}
