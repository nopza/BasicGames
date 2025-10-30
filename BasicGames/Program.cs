using System.Runtime.Versioning;
using System.Text;
using BasicGames.Modules;

namespace BasicGames
{
    [SupportedOSPlatform("windows")]
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8; // support emojis

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Console Games ===");
                Console.WriteLine("1. Tic-Tac-Toe ❌⭕");
                Console.WriteLine("2. Snake 🐍");
                Console.WriteLine("3. Hangman 👻");
                Console.WriteLine("4. Guess the Number 🎲");
                Console.WriteLine("5. Rock–Paper–Scissors ✊📄✂️");
                Console.WriteLine("6. Mini RPG Adventure ⚔️");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoose a game: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": TicTacToeGame.Play(); break;
                    case "2": SnakeGame.Play(); break;
                    case "3": HangmanGame.Play(); break;
                    case "4": GuessNumberGame.Play(); break;
                    case "5": RockPaperScissorsGame.Play(); break;
                    case "6": MiniRpgGame.Play(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("[!] Invalid choice! Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
