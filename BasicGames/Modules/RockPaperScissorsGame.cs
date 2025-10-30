using System.Text;
using BasicGames.Utils;

namespace BasicGames.Modules
{
    static class RockPaperScissorsGame
    {
        static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HighScores", "rps_highscores.txt");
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

        public static void ShowLeaderboard()
        {
            LoadHighScores();
            Console.Clear();
            Console.WriteLine("=== Rock–Paper–Scissors Leaderboard ===\n");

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
                    if (GameUtils.ConfirmExit())
                        return; // exit to main menu
                    else
                        continue;
                }

                if (choice == "0") return;
                else if (choice == "1")
                {
                    bool exitFromGame = StartGame();
                    if (exitFromGame)
                    {
                        if (GameUtils.ConfirmExit())
                            return; // ESC from gameplay confirmed → main menu
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter '1' to start or '0' to exit.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                }
            }
        }

        static bool StartGame()
        {
            Console.Clear();
            Console.WriteLine("=== Rock–Paper–Scissors ===");
            Console.WriteLine("First to 5 points wins!");

            int playerScore = 0;
            int computerScore = 0;
            Random rnd = new Random();

            while (playerScore < 5 && computerScore < 5)
            {
                Console.WriteLine("\nPress R for Rock, P for Paper, S for Scissors.");
                Console.WriteLine($"Score -> You: {playerScore} | Computer: {computerScore}");

                string? input = ReadInputWithEsc();
                if (input == null) return true; // signal to exit to main menu

                while (string.IsNullOrWhiteSpace(input) || !"RPS".Contains(input.ToUpper()))
                {
                    Console.WriteLine("[!] Invalid choice. Please enter R, P, or S.");
                    Console.WriteLine("Press Enter to try again...");
                    Console.ReadLine();
                    Console.Clear();
                    Console.WriteLine("=== Rock–Paper–Scissors ===");
                    Console.WriteLine("First to 5 points wins!");
                    Console.WriteLine($"\nPress R for Rock, P for Paper, S for Scissors.");
                    Console.WriteLine($"Score -> You: {playerScore} | Computer: {computerScore}");
                    input = ReadInputWithEsc();
                    if (input == null) return true; // ESC pressed
                }

                string playerChoice = input.ToUpper() switch
                {
                    "R" => "Rock",
                    "P" => "Paper",
                    "S" => "Scissors",
                    _ => throw new InvalidOperationException("This state should not be reachable.")
                };

                string[] options = { "Rock", "Paper", "Scissors" };
                string computerChoice = options[rnd.Next(options.Length)];

                Console.WriteLine($"You chose {playerChoice}, Computer chose {computerChoice}");

                if (playerChoice == computerChoice)
                {
                    Console.WriteLine("It's a draw!\n");
                }
                else if ((playerChoice == "Rock" && computerChoice == "Scissors") ||
                         (playerChoice == "Paper" && computerChoice == "Rock") ||
                         (playerChoice == "Scissors" && computerChoice == "Paper"))
                {
                    Console.WriteLine("You win this round!\n");
                    playerScore++;
                }
                else
                {
                    Console.WriteLine("Computer wins this round!\n");
                    computerScore++;
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("=== Rock–Paper–Scissors ===");
                Console.WriteLine("First to 5 points wins!");
            }

            Console.Clear();
            int finalScore = 0;
            if (playerScore > computerScore)
            {
                Console.WriteLine("🎉 Congratulations! You won the match!");
                finalScore = playerScore * 10;
            }
            else
            {
                Console.WriteLine("💀 You lost! Better luck next time.");
                finalScore = Math.Max(0, playerScore * 5);
            }

            Console.WriteLine($"Your final score: {finalScore}");

            if (finalScore > 0)
            {
                Console.Write("Enter your name: ");
                string playerName = Console.ReadLine()?.Trim() ?? "Player";
                highScores.Add((playerName, finalScore));
                highScores.Sort((a, b) => b.score.CompareTo(a.score));
                if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
                SaveHighScores();
            }

            Console.WriteLine("\nPress any key to return to RPS menu...");
            Console.ReadKey();
            Console.Clear();

            return false; // finished game normally
        }

        // --- Read input with ESC support ---
        static string? ReadInputWithEsc()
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
                else if (!char.IsControl(keyInfo.KeyChar) && inputBuilder.Length == 0)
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
