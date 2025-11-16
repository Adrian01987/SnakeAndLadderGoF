using SnakeAndLadderGoF.Core.Events;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.Squares;
using SnakeAndLadderGoF.Core.States;

namespace SnakeAndLadderGoF.UI;

public class ConsoleView
{
    private readonly Game _game;
    private readonly IConsole _console;

    public ConsoleView(Game game, IConsole console)
    {
        _game = game;
        _console = console;
        _game.GameEvent += OnGameUpdated;
    }

    private void OnGameUpdated(object? sender, GameEventArgs e)
    {
        switch (e.EventType)
        {
            case GameEventType.GameStarted:
                _console.Clear();
                WriteLineInColor("======================================", ConsoleColor.Cyan);
                WriteLineInColor("    Welcome to Snakes and Ladders!    ", ConsoleColor.Cyan);
                WriteLineInColor("======================================", ConsoleColor.Cyan);
                PrintBoard();
                break;

            case GameEventType.TurnStart:
                if (e.Player != null)
                {
                    WriteLineInColor($"\nIt's {e.Player.Name}'s ('{e.Player.Symbol}') turn (currently at square {e.Player.Position}).", ConsoleColor.Yellow);
                    _console.WriteLine("Press Enter to roll the die...");
                    _console.ReadLine(); // Pauses the game, waiting for user input.
                }
                break;

            case GameEventType.PlayerMoved:
                if (e.Player != null && e.DieRoll.HasValue)
                {
                    _console.WriteLine($"{e.Player.Name} rolled a {e.DieRoll.Value} and moves to square {e.Player.Position}.");
                    PrintBoard(); // Print the board immediately after the move.
                }
                break;

            case GameEventType.PlayerLandedOnSpecial:
                if (e.Player != null)
                {
                    // This event is now primarily for textual feedback, as the board handles visual state.
                    var square = _game.Board.GetSquare(e.Player.Position);
                    if (square is SnakeSquare)
                    {
                        WriteLineInColor($"Oh no! A snake sends {e.Player.Name} back!", ConsoleColor.Red);
                    }
                    else if (square is LadderSquare)
                    {
                        WriteLineInColor($"Great! A ladder helps {e.Player.Name} climb up!", ConsoleColor.Green);
                    }
                    _console.WriteLine($"...now at square {e.Player.Position}!");
                }
                break;

            case GameEventType.TurnEnded:
                // The PrintBoard() call is no longer needed here.
                break;

            case GameEventType.GameWon:
                if (e.Player != null)
                {
                    WriteLineInColor($"\n🎉 {e.Player.Name} has reached the final square and won the game! 🎉", ConsoleColor.Magenta);
                }
                break;

            case GameEventType.GameOver:
                WriteLineInColor("\n--- The game has ended. Thanks for playing! ---", ConsoleColor.DarkGray);
                break;
        }
    }

    private void PrintBoard()
    {
        _console.WriteLine("\n--- Game Board ---");

        var playerPositions = _game.Players.ToLookup(p => p.Position, p => p.Symbol);
        var specialMarkers = new Dictionary<int, (string Text, ConsoleColor Color)>();

        // Prepare snake and ladder markers
        int snakeId = 1;
        foreach (var snake in _game.Board.Snakes)
        {
            specialMarkers[snake.Key] = ($"[S{snakeId}h]", ConsoleColor.Red);
            specialMarkers[snake.Value] = ($"[S{snakeId}t]", ConsoleColor.DarkRed);
            snakeId++;
        }

        int ladderId = 1;
        foreach (var ladder in _game.Board.Ladders)
        {
            specialMarkers[ladder.Key] = ($"[L{ladderId}b]", ConsoleColor.Green);
            specialMarkers[ladder.Value] = ($"[L{ladderId}t]", ConsoleColor.DarkGreen);
            ladderId++;
        }

        int boardSize = _game.Board.Size;
        int cols = 10;
        int rows = boardSize / cols;

        for (int row = rows - 1; row >= 0; row--)
        {
            for (int col = 0; col < cols; col++)
            {
                int position = (row * cols) + (row % 2 == 0 ? col + 1 : cols - col);
                string output;

                if (playerPositions.Contains(position))
                {
                    output = $"[{string.Join("", playerPositions[position])}]";
                    WriteInColor(output, ConsoleColor.Yellow);
                }
                else if (specialMarkers.TryGetValue(position, out var marker))
                {
                    output = marker.Text;
                    WriteInColor(output, marker.Color);
                }
                else
                {
                    output = position.ToString();
                    WriteInColor(output, ConsoleColor.DarkGray);
                }
                _console.Write(new string(' ', 7 - output.Length));
            }
            _console.WriteLine(""); // This now correctly just moves to the next line for the next row.
        }

        if (playerPositions.Contains(0))
        {
            var playersAtStart = string.Join(", ", _game.Players.Where(p => p.Position == 0).Select(p => $"{p.Name} ('{p.Symbol}')"));
            WriteLineInColor($"At start: {playersAtStart}", ConsoleColor.Yellow);
        }
        _console.WriteLine("--------------------");
    }

    private void WriteLineInColor(string message, ConsoleColor color)
    {
        _console.ForegroundColor = color;
        _console.WriteLine(message);
        _console.ResetColor();
    }

    private void WriteInColor(string message, ConsoleColor color)
    {
        _console.ForegroundColor = color;
        _console.Write(message);
        _console.ResetColor();
    }
}
