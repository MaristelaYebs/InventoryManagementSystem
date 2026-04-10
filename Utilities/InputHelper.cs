using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem.Utilities
{
    /// <summary>
    /// Reusable console input helpers. All methods loop until input is valid.
    /// </summary>
    public static class InputHelper
    {
        public const int DefaultMinNameLength = 2;
        public const int DefaultMaxNameLength = 120;
        private static readonly Regex AllowedTextPattern = new Regex("^[A-Za-z0-9\\- ]+$", RegexOptions.Compiled);

        private static string ReadLineSafe()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        /// <summary>
        /// Reads a password from the console, masking input. Loops until non-empty and within length bounds.
        /// </summary>
        public static string GetPassword(string prompt, int minLength = 1, int maxLength = 128)
        {
            while (true)
            {
                Console.Write(prompt);

                string password = ReadPasswordMasked();
                password = password.Trim();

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

        /// <summary>Trims and rejects blank input.</summary>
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

        /// <summary>
        /// Trims and validates text input. Allowed characters: letters, numbers, spaces, and dash (-).
        /// </summary>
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

        /// <summary>Backward-compatible alias.</summary>
        public static string ReadRequiredString(string prompt)
        {
            return GetNonEmptyString(prompt);
        }

        /// <summary>Integer in [min, max] inclusive.</summary>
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

        /// <summary>Integer &gt;= min with no upper bound.</summary>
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

        /// <summary>Any valid 32-bit integer (no min/max besides parse range).</summary>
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

        /// <summary>Backward-compatible: default min means no lower bound.</summary>
        public static int ReadInt(string prompt, int minValue = int.MinValue)
        {
            if (minValue == int.MinValue)
                return GetValidIntAny(prompt);
            return GetValidInt(prompt, minValue);
        }

        private static bool TryParseDecimal(string input, out decimal value)
        {
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;
            return decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Non-negative decimal by default; use min &gt; 0 for strictly positive prices.</summary>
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

        /// <summary>Backward-compatible decimal reader.</summary>
        public static decimal ReadDecimal(string message, decimal minValue = 0)
        {
            return GetValidDecimal(message, minValue);
        }

        /// <summary>Y/N style confirmation (accepts Y, N, YES, NO).</summary>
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
