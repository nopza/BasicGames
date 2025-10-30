using System.Runtime.Versioning;
using Games.Utils; // make sure GameUtils.cs is in this namespace
using System.Text;

namespace Games.Modules
{
    [SupportedOSPlatform("windows")]
    static class SnakeGame
    {
        static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Highscores", "snake_highscores.txt");
        static List<(string name, int score)> highScores = new List<(string, int)>();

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
            ResetConsole();
            LoadHighScores();
            Console.WriteLine("=== Snake Leaderboard ===\n");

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
                    if (GameUtils.ConfirmExit()) return; // exit to main menu
                    else continue;
                }

                if (choice == "0") return; // exit to main menu
                else if (choice == "1")
                {
                    bool stayInSnake = StartGame();
                    if (!stayInSnake) return; // exit to main menu
                }
            }
        }

        static bool StartGame()
        {
            ResetConsole();
            Console.CursorVisible = false;

            // --- Difficulty selection ---
            Console.WriteLine("Select Difficulty:");
            Console.WriteLine("1. Easy");
            Console.WriteLine("2. Normal");
            Console.WriteLine("3. Hard");
            Console.Write("Choice: ");

            string? diffChoice = GameUtils.ReadChoice();
            if (diffChoice == null)
            {
                if (GameUtils.ConfirmExit()) return false; // exit main menu
                else return true; // back to leaderboard
            }

            int baseSleep = diffChoice switch
            {
                "1" => 180,
                "3" => 80,
                _ => 120
            };

            bool exitToMain = RunGameLoop(baseSleep);
            return !exitToMain; // false = exit to main menu, true = back to leaderboard
        }

        static bool RunGameLoop(int baseSleep)
        {
            int width = 30, height = 15;
            Console.SetWindowSize(width + 2, height + 6);
            Console.SetBufferSize(width + 2, height + 6);

            // --- Initialize game state ---
            var snake = new List<(int x, int y)> { (width / 2, height / 2) };
            (int x, int y) food = (new Random().Next(0, width), new Random().Next(0, height));
            int dx = 1, dy = 0;
            bool gameOver = false;
            int score = 0;

            void DrawPoint(int x, int y, char c)
            {
                Console.SetCursorPosition(x + 1, y + 1);
                Console.Write(c);
            }

            void DrawBorder()
            {
                for (int i = 0; i <= width; i++)
                {
                    Console.SetCursorPosition(i, 0); Console.Write("-");
                    Console.SetCursorPosition(i, height + 1); Console.Write("-");
                }
                for (int i = 0; i < height; i++)
                {
                    Console.SetCursorPosition(0, i + 1); Console.Write("|");
                    Console.SetCursorPosition(width + 1, i + 1); Console.Write("|");
                }
            }

            void DrawEverything()
            {
                ResetConsole();
                DrawBorder();
                DrawPoint(food.x, food.y, '*');
                foreach (var s in snake)
                    DrawPoint(s.x, s.y, 'O');
                Console.SetCursorPosition(0, height + 2);
                Console.Write($"Score: {score}    ");
            }

            DrawEverything();

            // --- Game loop ---
            while (!gameOver)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.UpArrow && dy != 1) { dx = 0; dy = -1; }
                    if (key == ConsoleKey.DownArrow && dy != -1) { dx = 0; dy = 1; }
                    if (key == ConsoleKey.LeftArrow && dx != 1) { dx = -1; dy = 0; }
                    if (key == ConsoleKey.RightArrow && dx != -1) { dx = 1; dy = 0; }

                    if (key == ConsoleKey.Escape)
                    {
                        if (GameUtils.ConfirmExit())
                        {
                            ResetConsole();
                            return true; // exit to main menu
                        }
                        else
                        {
                            DrawEverything(); // redraw everything after cancel
                            continue;
                        }
                    }
                }

                var head = snake[0];
                var newHead = (x: head.x + dx, y: head.y + dy);

                if (newHead.x < 0 || newHead.x >= width ||
                    newHead.y < 0 || newHead.y >= height ||
                    snake.Exists(s => s.x == newHead.x && s.y == newHead.y))
                {
                    gameOver = true;
                    break;
                }

                snake.Insert(0, newHead);
                DrawPoint(newHead.x, newHead.y, 'O');
                DrawPoint(head.x, head.y, 'o');

                if (newHead == food)
                {
                    score++;
                    var rnd = new Random();
                    do { food = (rnd.Next(0, width), rnd.Next(0, height)); }
                    while (snake.Exists(s => s.x == food.x && s.y == food.y));
                    DrawPoint(food.x, food.y, '*');
                }
                else
                {
                    var tail = snake[snake.Count - 1];
                    DrawPoint(tail.x, tail.y, ' ');
                    snake.RemoveAt(snake.Count - 1);
                }

                Console.SetCursorPosition(0, height + 2);
                Console.Write($"Score: {score}    ");

                int sleepTime = baseSleep;
                if (dx == 0) sleepTime += 20;
                Thread.Sleep(sleepTime);
            }

            // --- Game Over & Name Input ---
            int promptLine = height + 3;
            Console.SetCursorPosition(0, promptLine);
            Console.WriteLine("*** GAME OVER 💀 ***");
            Console.WriteLine($"Final Score: {score}");

            Console.CursorVisible = false;
            Console.Write("Enter your name: ");
            string playerName = Console.ReadLine()?.Trim() ?? "Player";
            Console.CursorVisible = false;

            if (score > 0)
            {
                highScores.Add((playerName, score));
                highScores.Sort((a, b) => b.score.CompareTo(a.score));
                if (highScores.Count > 5) highScores.RemoveRange(5, highScores.Count - 5);
                SaveHighScores();
            }

            Console.WriteLine("\nPress any key to return to Snake menu...");
            Console.ReadKey();

            ResetConsole();

            return false; // back to leaderboard
        }

        static void ResetConsole()
        {
            try
            {
                Console.SetBufferSize(80, 25);
                Console.SetWindowSize(80, 25);
            }
            catch { } // ignore if resizing fails
            Console.Clear();
            Console.CursorVisible = false;
        }
    }
}
