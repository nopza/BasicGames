using System.Text;

namespace BasicGames.Utils
{
    public static class GameUtils
    {
        /// <summary>
        /// Shared method to confirm exit to main menu.
        /// Returns true if player confirms exit.
        /// </summary>
        public static bool ConfirmExit()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Do you want to exit to main menu?");
                Console.WriteLine("1. Yes");
                Console.WriteLine("0. No");
                Console.Write("> ");

                string? confirm = ReadChoice();
                if (confirm == "1") return true;
                if (confirm == "0") return false;

                Console.Clear();
                Console.WriteLine("[!] Invalid choice. Enter 0 or 1.");
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        /// <summary>
        /// Shared method to read numeric input with escape key handling.
        /// Returns null if Escape is pressed.
        /// </summary>
        public static string? ReadChoice()
        {
            var inputBuilder = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            while (true)
            {
                keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                    return null;

                if (keyInfo.Key == ConsoleKey.Enter)
                    break;

                if (keyInfo.Key == ConsoleKey.Backspace && inputBuilder.Length > 0)
                {
                    inputBuilder.Remove(inputBuilder.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (char.IsDigit(keyInfo.KeyChar) && inputBuilder.Length == 0)
                {
                    inputBuilder.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }
            }

            Console.WriteLine();
            return inputBuilder.Length == 0 ? "" : inputBuilder.ToString();
        }
    }
}
