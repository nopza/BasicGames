using System.Text;
using BasicGames.Utils;

namespace BasicGames.Modules
{
    static class HangmanGame
    {
        static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Highscores", "hangman_highscores.txt");
        static List<(string name, int score)> highScores = new List<(string, int)>();

        static string[] words = new string[]
        {
            "computer", "programming", "console", "snake", "tictactoe",
            "hangman", "game", "leaderboard", "challenge", "keyboard",
            "monitor", "algorithm", "function", "variable", "object",
            "class", "method", "interface", "inheritance", "encapsulation",
            "polymorphism", "abstraction", "constructor", "debugging", "exception",
            "thread", "array", "string", "boolean", "integer",
            "namespace", "package", "library", "framework", "database",
            "server", "client", "protocol", "network", "encryption",
            "authentication", "authorization", "compiler", "interpreter", "syntax",
            "parameter", "argument", "recursion", "iteration", "expression"
        };

        static void LoadHighScores()
        {
            highScores.Clear();
            if (!File.Exists(filePath)) return;
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(',');
                if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                    highScores.Add((parts[0], score));
            }
            highScores.Sort((a, b) => b.score.CompareTo(a.score));
            if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
        }

        static void SaveHighScores()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            using var writer = new StreamWriter(filePath);
            foreach (var hs in highScores)
                writer.WriteLine($"{hs.name},{hs.score}");
        }

        public static void ShowLeaderboard()
        {
            LoadHighScores();
            Console.Clear();
            Console.WriteLine("=== Hangman Leaderboard ===\n");

            if (highScores.Count == 0)
                Console.WriteLine("No high scores yet.\n");
            else
            {
                int rank = 1;
                foreach (var hs in highScores)
                {
                    Console.WriteLine($"{rank}. {hs.name} - {hs.score}");
                    rank++;
                }
                Console.WriteLine();
            }

            Console.WriteLine("1. Start Game");
            Console.WriteLine("0. Back to Menu");
            Console.Write("\nChoose: ");
        }

        public static void Play()
        {
            while (true)
            {
                ShowLeaderboard();
                string? choice = GameUtils.ReadChoice();

                if (choice == null)
                {
                    if (GameUtils.ConfirmExit()) return; // Exit to main menu
                    else continue;
                }

                switch (choice)
                {
                    case "0":
                        return; // Back to main menu
                    case "1":
                        bool exitMainMenu = StartGame();
                        if (exitMainMenu) return; // ESC during gameplay confirmed exit → main menu
                        break;
                    default:
                        Console.WriteLine("[!] Invalid choice. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // Return true if player wants to exit to main menu
        static bool StartGame()
        {
            Console.CursorVisible = true;
            Console.Clear();

            string word = words[new Random().Next(words.Length)].ToLower();
            char[] guessed = new string('_', word.Length).ToCharArray();
            HashSet<char> guessedLetters = new HashSet<char>();
            int remainingAttempts = 6;
            int score = 0;

            while (remainingAttempts > 0 && new string(guessed) != word)
            {
                Console.Clear();
                Console.WriteLine("=== Hangman ===");
                Console.WriteLine($"Word: {string.Join(" ", guessed)}");
                Console.WriteLine($"Guessed letters: {string.Join(", ", guessedLetters)}");
                Console.WriteLine($"Remaining attempts: {remainingAttempts}");
                Console.Write("\nEnter a letter (ESC to quit): ");

                string? inputLine = ReadLetterWithExit()?.ToLower();
                if (inputLine == null)
                {
                    if (GameUtils.ConfirmExit()) return true; // Exit to main menu
                    else continue;
                }

                char input = inputLine[0];

                if (!char.IsLetter(input))
                {
                    Console.WriteLine($"\n'{input}' is not a letter. Please enter a valid letter.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    continue;
                }

                if (guessedLetters.Contains(input))
                {
                    Console.WriteLine($"\nYou've already guessed '{input}'. Try a different one.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    continue;
                }

                guessedLetters.Add(input);

                if (word.Contains(input))
                {
                    for (int i = 0; i < word.Length; i++)
                        if (word[i] == input) guessed[i] = input;
                    score += 10;
                }
                else
                {
                    remainingAttempts--;
                }
            }

            Console.Clear();
            if (new string(guessed) == word)
            {
                Console.WriteLine("🎉 You guessed the word!");
                score += remainingAttempts * 5;
            }
            else
            {
                Console.WriteLine("💀 You failed! The word was: " + word);
            }

            Console.WriteLine($"Your score: {score}");

            if (score > 0)
            {
                Console.Write("Enter your name: ");
                string playerName = Console.ReadLine()?.Trim() ?? "Player";
                highScores.Add((playerName, score));
                highScores.Sort((a, b) => b.score.CompareTo(a.score));
                if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
                SaveHighScores();
            }

            Console.WriteLine("\nPress any key to return to Hangman leaderboard...");
            Console.ReadKey();
            Console.Clear();
            Console.CursorVisible = true;

            return false; // continue to leaderboard
        }

        static string? ReadLetterWithExit()
        {
            StringBuilder inputBuilder = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            while (true)
            {
                keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                    return null;

                if (keyInfo.Key == ConsoleKey.Backspace && inputBuilder.Length > 0)
                {
                    inputBuilder.Remove(inputBuilder.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (char.IsLetter(keyInfo.KeyChar) && inputBuilder.Length == 0)
                {
                    inputBuilder.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    if (inputBuilder.Length == 0)
                        continue;
                    else
                        break;
                }
            }

            Console.WriteLine();
            return inputBuilder.ToString();
        }
    }
}
