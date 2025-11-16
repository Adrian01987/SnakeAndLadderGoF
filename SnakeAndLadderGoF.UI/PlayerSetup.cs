using SnakeAndLadderGoF.Core.Factories;
using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.UI;

public class PlayerSetup(IConsole console)
{
    private readonly IConsole _console = console;
    private static readonly Random _random = new();

    public List<Player> CreatePlayers()
    {
        _console.Clear();
        _console.WriteLine("--- Player Setup ---");

        int playerCount = GetPlayerCount();
        var players = new List<Player>();
        var usedSymbols = new HashSet<char>();

        for (int i = 0; i < playerCount; i++)
        {
            string name = GetPlayerName(i + 1);
            char symbol = GetUniqueSymbol(usedSymbols);
            usedSymbols.Add(symbol);
            players.Add(new Player(name, symbol));
        }

        DisplayPlayerInfo(players);
        return players;
    }

    public IGameBoardFactory SelectGameModeFactory()
    {
        _console.WriteLine("\n--- Game Mode Selection ---");
        while (true)
        {
            _console.WriteLine("Choose a game mode:");
            _console.WriteLine("1. Normal (Standard experience)");
            _console.WriteLine("2. Chaotic (More snakes and ladders)");
            _console.WriteLine("3. Extreme (Even more snakes and ladders!)");
            _console.Write("Enter your choice (1-3): ");

            switch (_console.ReadLine())
            {
                case "1":
                    return new NormalGameBoardFactory();
                case "2":
                    return new ChaoticGameBoardFactory();
                case "3":
                    return new ExtremeGameBoardFactory();
                default:
                    _console.WriteLine("Invalid choice. Please enter a number between 1 and 3.");
                    break;
            }
        }
    }

    private int GetPlayerCount()
    {
        while (true)
        {
            _console.Write("Enter the number of players (2-4): ");
            if (int.TryParse(_console.ReadLine(), out int count) && count is >= 2 and <= 4)
            {
                return count;
            }
            _console.WriteLine("Invalid input. Please enter a number between 2 and 4.");
        }
    }

    private string GetPlayerName(int playerNumber)
    {
        while (true)
        {
            _console.Write($"Enter name for Player {playerNumber}: ");
            string? name = _console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }
            _console.WriteLine("Name cannot be empty.");
        }
    }

    private static char GetUniqueSymbol(HashSet<char> usedSymbols)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
        while (true)
        {
            char symbol = chars[_random.Next(chars.Length)];
            if (!usedSymbols.Contains(symbol))
            {
                return symbol;
            }
        }
    }

    private void DisplayPlayerInfo(List<Player> players)
    {
        _console.WriteLine("\n--- Players ---");
        foreach (var player in players)
        {
            _console.WriteLine($"- {player.Name} will be represented by the symbol '{player.Symbol}'");
        }
    }
}