using System.Runtime.Versioning;
using BasicGames.Utils;

namespace BasicGames.Modules
{
    [SupportedOSPlatform("windows")]
    static class TicTacToeGame
    {
        static char[,] board = {
            { '1', '2', '3' },
            { '4', '5', '6' },
            { '7', '8', '9' }
        };
        static char currentPlayer = 'X';

        public static void Play()
        {
            ResetBoard();
            int moves = 0;
            bool gameWon = false;

            while (moves < 9 && !gameWon)
            {
                Console.Clear();
                PrintBoard();

                Console.WriteLine($"Player {currentPlayer}, choose a position (1-9) or ESC to quit: ");
                string? input = GameUtils.ReadChoice();

                if (input == null) // ESC pressed
                {
                    if (GameUtils.ConfirmExit()) return;
                    else continue;
                }

                if (!int.TryParse(input, out int pos) || pos < 1 || pos > 9)
                {
                    ShowTemporaryMessage("[!] Invalid input! Enter a number between 1-9 and press Enter.");
                    continue;
                }

                if (MakeMove(pos))
                {
                    moves++;
                    gameWon = CheckWin();
                    if (!gameWon) SwitchPlayer();
                }
                else
                {
                    ShowTemporaryMessage("[X] That spot is taken! Press Enter...");
                }
            }

            Console.Clear();
            PrintBoard();
            if (gameWon)
                Console.WriteLine($"*** Player {currentPlayer} WINS! 🎉 ***");
            else
                Console.WriteLine(">>> It's a draw! 🤝 <<<");

            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void ShowTemporaryMessage(string message)
        {
            Console.WriteLine("\n" + message);
            Console.ReadLine(); // wait Enter
        }

        static void ResetBoard()
        {
            board = new char[,] {
                { '1', '2', '3' },
                { '4', '5', '6' },
                { '7', '8', '9' }
            };
            currentPlayer = 'X';
        }

        static void PrintBoard()
        {
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" {board[i, 0]} | {board[i, 1]} | {board[i, 2]} ");
                if (i < 2) Console.WriteLine("---+---+---");
            }
            Console.WriteLine();
        }

        static bool MakeMove(int pos)
        {
            int row = (pos - 1) / 3;
            int col = (pos - 1) % 3;

            if (board[row, col] != 'X' && board[row, col] != 'O')
            {
                board[row, col] = currentPlayer;
                return true;
            }
            return false;
        }

        static void SwitchPlayer() =>
            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';

        static bool CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == currentPlayer && board[i, 1] == currentPlayer && board[i, 2] == currentPlayer) return true;
                if (board[0, i] == currentPlayer && board[1, i] == currentPlayer && board[2, i] == currentPlayer) return true;
            }
            if (board[0, 0] == currentPlayer && board[1, 1] == currentPlayer && board[2, 2] == currentPlayer) return true;
            if (board[0, 2] == currentPlayer && board[1, 1] == currentPlayer && board[2, 0] == currentPlayer) return true;

            return false;
        }
    }
}
