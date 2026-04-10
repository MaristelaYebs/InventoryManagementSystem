using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem.Utilities
{
    // Shared console readers; most methods loop until the value is valid (or cancel returns null).
    public static class InputHelper
    {
        public const int DefaultMinNameLength = 2;
        public const int DefaultMaxNameLength = 120;
        public const string CancelToken = "cancel";
        private static readonly Regex AllowedTextPattern = new Regex("^[A-Za-z0-9\\- ]+$", RegexOptions.Compiled);

        // Avoids null when stdin ends (treat as empty line).
        private static string ReadLineSafe()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        public static bool IsCancel(string input)
        {
            return input != null && input.Trim().Equals(CancelToken, StringComparison.OrdinalIgnoreCase);
        }

        // Reminds the user they can type cancel to leave the current task.
        public static void WriteTextCancelHint()
        {
            Console.WriteLine("  Type " + CancelToken + " at any prompt to return to the main menu.");
        }

        // Explains that 0 aborts ID prompts where IDs start at 1.
        public static void WriteIdCancelHint()
        {
            Console.WriteLine("  Enter 0 at ID prompts to return to the main menu.");
        }

        // Masked password; returns null if the user enters cancel.
        public static string GetPassword(string prompt, int minLength = 1, int maxLength = 128)
        {
            while (true)
            {
                Console.Write(prompt);

                string password = ReadPasswordMasked();
                password = password.Trim();

                if (IsCancel(password))
                {
                    Console.WriteLine();
                    return null;
                }

                if (password.Length == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid input. Password cannot be empty.");
                    continue;
                }

                if (password.Length < minLength)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Invalid input. Enter at least {minLength} character(s).");
                    continue;
                }

                if (password.Length > maxLength)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Invalid input. Enter at most {maxLength} character(s).");
                    continue;
                }

                Console.WriteLine();
                return password;
            }
        }

        // Collects characters without echo; shows * and supports backspace.
        private static string ReadPasswordMasked()
        {
            var sb = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Length--;
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (char.IsControl(key.KeyChar))
                    continue;

                sb.Append(key.KeyChar);
                Console.Write("*");
            }

            return sb.ToString();
        }

        // Non-empty trimmed text with length bounds.
        public static string GetNonEmptyString(string prompt, int minLength = DefaultMinNameLength, int maxLength = DefaultMaxNameLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Text cannot be empty.");
                    continue;
                }

                if (input.Length < minLength)
                {
                    Console.WriteLine($"Invalid input. Enter at least {minLength} character(s).");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Invalid input. Enter at most {maxLength} character(s).");
                    continue;
                }

                return input;
            }
        }

        // Like GetNonEmptyString but returns null if the user types cancel.
        public static string GetNonEmptyStringCancelable(string prompt, int minLength = DefaultMinNameLength, int maxLength = DefaultMaxNameLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (IsCancel(input))
                    return null;

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Text cannot be empty.");
                    continue;
                }

                if (input.Length < minLength)
                {
                    Console.WriteLine($"Invalid input. Enter at least {minLength} character(s).");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Invalid input. Enter at most {maxLength} character(s).");
                    continue;
                }

                return input;
            }
        }

        // Letters, digits, spaces, dash only; returns null if the user types cancel.
        public static string GetValidatedStringCancelable(string prompt, int minLength = DefaultMinNameLength, int maxLength = DefaultMaxNameLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (IsCancel(input))
                    return null;

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Text cannot be empty.");
                    continue;
                }

                if (input.Length < minLength)
                {
                    Console.WriteLine($"Invalid input. Enter at least {minLength} character(s).");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Invalid input. Enter at most {maxLength} character(s).");
                    continue;
                }

                if (!AllowedTextPattern.IsMatch(input))
                {
                    Console.WriteLine("Invalid input. Only letters, numbers, spaces, and dash (-) are allowed.");
                    continue;
                }

                return input;
            }
        }

        // Letters, digits, spaces, dash only (non-cancelable loop).
        public static string GetValidatedString(string prompt, int minLength = DefaultMinNameLength, int maxLength = DefaultMaxNameLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Text cannot be empty.");
                    continue;
                }

                if (input.Length < minLength)
                {
                    Console.WriteLine($"Invalid input. Enter at least {minLength} character(s).");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Invalid input. Enter at most {maxLength} character(s).");
                    continue;
                }

                if (!AllowedTextPattern.IsMatch(input))
                {
                    Console.WriteLine("Invalid input. Only letters, numbers, spaces, and dash (-) are allowed.");
                    continue;
                }

                return input;
            }
        }

        // Calls GetNonEmptyString for older call sites.
        public static string ReadRequiredString(string prompt)
        {
            return GetNonEmptyString(prompt);
        }

        // Bounded int; cancel or 0 when min >= 1 returns null.
        public static int? GetValidIntCancelable(string prompt, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (IsCancel(input))
                        return null;

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number only.");
                        continue;
                    }

                    if (min >= 1 && value == 0)
                        return null;

                    if (value < min || value > max)
                    {
                        Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // Int with lower bound; cancel or 0 when min >= 1 returns null.
        public static int? GetValidIntCancelable(string prompt, int min)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (IsCancel(input))
                        return null;

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number only.");
                        continue;
                    }

                    if (min >= 1 && value == 0)
                        return null;

                    if (value < min)
                    {
                        Console.WriteLine($"Invalid input. Enter a number of at least {min}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // Decimal with optional max; cancel returns null.
        public static decimal? GetValidDecimalCancelable(string prompt, decimal min, decimal? max = null)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (IsCancel(input))
                        return null;

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!TryParseDecimal(input, out decimal value))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid price or amount.");
                        continue;
                    }

                    if (value < min)
                    {
                        Console.WriteLine($"Invalid input. Value must be at least {min.ToString(CultureInfo.CurrentCulture)}.");
                        continue;
                    }

                    if (max.HasValue && value > max.Value)
                    {
                        Console.WriteLine($"Invalid input. Value must be at most {max.Value.ToString(CultureInfo.CurrentCulture)}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // true/false or null when the user types cancel.
        public static bool? GetYesNoCancelable(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (IsCancel(input))
                    return null;

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Enter Y, N, or cancel.");
                    continue;
                }

                if (input.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("YES", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (input.Equals("N", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("NO", StringComparison.OrdinalIgnoreCase))
                    return false;

                Console.WriteLine("Invalid input. Enter Y, N, or cancel.");
            }
        }

        // Menu-safe bounded int (no cancel path).
        public static int GetValidInt(string prompt, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number only.");
                        continue;
                    }

                    if (value < min || value > max)
                    {
                        Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // Int at least min (no upper cap).
        public static int GetValidInt(string prompt, int min)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number only.");
                        continue;
                    }

                    if (value < min)
                    {
                        Console.WriteLine($"Invalid input. Enter a number of at least {min}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // Any int that fits in Int32.
        public static int GetValidIntAny(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number only.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // int.MinValue default means use GetValidIntAny instead of a floor.
        public static int ReadInt(string prompt, int minValue = int.MinValue)
        {
            if (minValue == int.MinValue)
                return GetValidIntAny(prompt);
            return GetValidInt(prompt, minValue);
        }

        // Tries current culture first, then invariant (decimal point).
        private static bool TryParseDecimal(string input, out decimal value)
        {
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;
            return decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        // Non-cancelable decimal reader with min (and optional max).
        public static decimal GetValidDecimal(string prompt, decimal min, decimal? max = null)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = ReadLineSafe().Trim();

                    if (input.Length == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a number only.");
                        continue;
                    }

                    if (!TryParseDecimal(input, out decimal value))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid price or amount.");
                        continue;
                    }

                    if (value < min)
                    {
                        Console.WriteLine($"Invalid input. Value must be at least {min.ToString(CultureInfo.CurrentCulture)}.");
                        continue;
                    }

                    if (max.HasValue && value > max.Value)
                    {
                        Console.WriteLine($"Invalid input. Value must be at most {max.Value.ToString(CultureInfo.CurrentCulture)}.");
                        continue;
                    }

                    return value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid input. " + ex.Message);
                }
            }
        }

        // Wrapper around GetValidDecimal(min).
        public static decimal ReadDecimal(string message, decimal minValue = 0)
        {
            return GetValidDecimal(message, minValue);
        }

        // Yes/no only (no cancel).
        public static bool GetYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineSafe().Trim();

                if (input.Length == 0)
                {
                    Console.WriteLine("Invalid input. Enter Y or N.");
                    continue;
                }

                if (input.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("YES", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (input.Equals("N", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("NO", StringComparison.OrdinalIgnoreCase))
                    return false;

                Console.WriteLine("Invalid input. Enter Y or N.");
            }
        }
    }
}
