using SnakeAndLadderGoF.Core.Squares;

namespace SnakeAndLadderGoF.Core.Models;

public class GameBoard
{
    public int Size { get; }
    private readonly Dictionary<int, ISquare> _squares;
    public IReadOnlyDictionary<int, int> Snakes { get; }
    public IReadOnlyDictionary<int, int> Ladders { get; }

    public GameBoard(int size, Dictionary<int, ISquare> squares, IReadOnlyDictionary<int, int> snakes, IReadOnlyDictionary<int, int> ladders)
    {
        Size = size;
        _squares = squares;
        Snakes = snakes;
        Ladders = ladders;
    }

    public int GetTargetPosition(int currentPosition, int roll)
    {
        int nextPosition = currentPosition + roll;
        return nextPosition > Size ? currentPosition : nextPosition;
    }

    public ISquare GetSquare(int position)
    {
        return _squares[position];
    }
}
