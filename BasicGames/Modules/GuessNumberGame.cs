using System.Text;
using BasicGames.Utils;

namespace BasicGames.Modules
{
    static class GuessNumberGame
    {
        static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Highscores", "guessnumber_highscores.txt");
        static List<(string name, int score)> highScores = new List<(string, int)>();

        static void LoadHighScores()
        {
            highScores.Clear();
            if (!File.Exists(filePath)) return;
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(',');
                if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                {
                    highScores.Add((parts[0], score));
                }
            }
            highScores.Sort((a, b) => b.score.CompareTo(a.score));
            if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
        }

        static void SaveHighScores()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            using (var writer = new StreamWriter(filePath))
            {
                foreach (var hs in highScores)
                    writer.WriteLine($"{hs.name},{hs.score}");
            }
        }

        public static void Play()
        {
            while (true)
            {
                ShowLeaderboard();
                string? choice = ReadLineWithESC();

                if (choice == null)
                {
                    if (GameUtils.ConfirmExit()) return; // exit to main menu
                    else continue; // return to leaderboard
                }

                if (choice == "0") return; // back to main menu
                else if (choice == "1")
                {
                    bool exitFromGame = StartGame();
                    if (exitFromGame) return; // ESC during gameplay exits to main menu
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter '1' to start or '0' to exit.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                }
            }
        }

        static void ShowLeaderboard()
        {
            LoadHighScores();
            Console.Clear();
            Console.WriteLine("=== Guess the Number Leaderboard ===\n");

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

        static bool StartGame()
        {
            Console.Clear();
            int maxNumber = 0;
            int maxAttempts = 0;

            // --- Difficulty selection ---
            while (true)
            {
                Console.WriteLine("Select Difficulty:");
                Console.WriteLine("1. Easy (1-10, 10 attempts)");
                Console.WriteLine("2. Medium (1-50, 8 attempts)");
                Console.WriteLine("3. Hard (1-100, 5 attempts)");
                Console.Write("Choice: ");

                string? diffChoice = ReadLineWithESC();

                if (diffChoice == null)
                {
                    if (GameUtils.ConfirmExit()) return true; // exit to main menu
                    else continue;
                }

                if (diffChoice == "1") { maxNumber = 10; maxAttempts = 10; break; }
                else if (diffChoice == "2") { maxNumber = 50; maxAttempts = 8; break; }
                else if (diffChoice == "3") { maxNumber = 100; maxAttempts = 5; break; }
                else
                {
                    Console.WriteLine("\nInvalid choice. Please enter 1-3.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                }
            }

            Random rnd = new Random();
            int numberToGuess = rnd.Next(1, maxNumber + 1);
            int attempts = 0;
            int score = 0;
            HashSet<int> guessedNumbers = new HashSet<int>();

            Console.Clear();
            Console.WriteLine($"I have chosen a number between 1 and {maxNumber}. You have {maxAttempts} attempts.");

            while (attempts < maxAttempts)
            {
                Console.WriteLine($"\nAttempts left: {maxAttempts - attempts}");
                Console.WriteLine($"Numbers already guessed: {string.Join(", ", guessedNumbers)}");
                Console.Write("Enter your guess: ");

                string? guessInput = ReadLineWithESC();
                if (guessInput == null)
                {
                    if (GameUtils.ConfirmExit()) return true; // exit to main menu
                    else continue;
                }

                if (!int.TryParse(guessInput, out int guess))
                {
                    Console.WriteLine("[!] Invalid input. Enter a number.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                    Console.WriteLine($"I have chosen a number between 1 and {maxNumber}. You have {maxAttempts} attempts.");
                    continue;
                }

                if (guessedNumbers.Contains(guess))
                {
                    Console.WriteLine($"[!] Already guessed {guess}. Try again.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                    Console.WriteLine($"I have chosen a number between 1 and {maxNumber}. You have {maxAttempts} attempts.");
                    continue;
                }

                guessedNumbers.Add(guess);
                attempts++;

                if (guess == numberToGuess)
                {
                    Console.WriteLine($"\n🎉 Correct! You guessed the number in {attempts} attempts.");
                    score = Math.Max(0, 100 - attempts * 5);
                    break;
                }
                else if (guess < numberToGuess)
                {
                    Console.WriteLine("Too low! Try again.");
                }
                else
                {
                    Console.WriteLine("Too high! Try again.");
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Console.WriteLine($"I have chosen a number between 1 and {maxNumber}. You have {maxAttempts} attempts.");
            }

            Console.Clear();
            if (attempts >= maxAttempts && score == 0)
                Console.WriteLine($"💀 Game Over! The number was {numberToGuess}.");
            else
                Console.WriteLine($"🎉 You won! Your score: {score}");

            if (score > 0)
            {
                Console.Write("Enter your name: ");
                string playerName = Console.ReadLine()?.Trim() ?? "Player";
                highScores.Add((playerName, score));
                highScores.Sort((a, b) => b.score.CompareTo(a.score));
                if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
                SaveHighScores();
            }

            Console.WriteLine("\nPress any key to return to Guess the Number menu...");
            Console.ReadKey();
            Console.Clear();

            return false; // normal exit, not from ESC
        }

        // --- Read line with ESC handling ---
        static string? ReadLineWithESC()
        {
            StringBuilder inputBuilder = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            do
            {
                keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                    return null; // ESC pressed

                if (keyInfo.Key == ConsoleKey.Backspace && inputBuilder.Length > 0)
                {
                    inputBuilder.Remove(inputBuilder.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (keyInfo.KeyChar != '\0' && !char.IsControl(keyInfo.KeyChar))
                {
                    inputBuilder.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }

            } while (keyInfo.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return inputBuilder.ToString();
        }
    }
}
