using SnakeAndLadderGoF.Core.Factories;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.Squares;

namespace SnakeAndLadderGoF.Core.Builders;

public class GameBoardBuilder
{
    private int _boardSize = 100;
    private readonly Dictionary<int, int> _snakes = [];
    private readonly Dictionary<int, int> _ladders = [];

    public GameBoardBuilder WithBoardSize(int boardSize)
    {
        if(boardSize <= 1)
        {
            throw new ArgumentException("Board size must be bigger than 1.", nameof(boardSize));
        }

        _boardSize = boardSize;
        return this;
    }

    public GameBoardBuilder WithSnake(int head, int tail)
    {
        if(head <= tail)
        {
            throw new ArgumentException("Snake head must be greater than tail.");
        }

        ValidatePosition(head, "Snake head");
        ValidatePosition(tail, "Snake tail");

        _snakes[head] = tail;
        return this;
    }

    public GameBoardBuilder WithLadder(int bottom, int top)
    {
        if(bottom >= top)
        {
            throw new ArgumentException("Ladder bottom must be less than top.");
        }

        ValidatePosition(bottom, "Ladder bottom");
        ValidatePosition(top, "Ladder top");

        _ladders[bottom] = top;
        return this;
    }

    public GameBoard Build()
    {
        var squares = new Dictionary<int, ISquare>();
        for (int i = 1; i <= _boardSize; i++)
        {
            squares[i] = SquareFactory.CreateSquare(i, _snakes, _ladders);
        }

        return new GameBoard(_boardSize, squares, _snakes, _ladders);
    }

    private void ValidatePosition(int position, string entityDescription)
    {
        if (position == 1)
            throw new InvalidOperationException($"Cannot place {entityDescription} at the starting square (position 1).");
        if (position == _boardSize)
            throw new InvalidOperationException($"Cannot place {entityDescription} at the final square (position {_boardSize}).");
        if (_snakes.ContainsKey(position))
            throw new InvalidOperationException($"Cannot place {entityDescription} at position {position}. It is already a snake head.");
        if (_snakes.ContainsValue(position))
            throw new InvalidOperationException($"Cannot place {entityDescription} at position {position}. It is already a snake tail.");
        if (_ladders.ContainsKey(position))
            throw new InvalidOperationException($"Cannot place {entityDescription} at position {position}. It is already a ladder bottom.");
        if (_ladders.ContainsValue(position))
            throw new InvalidOperationException($"Cannot place {entityDescription} at position {position}. It is already a ladder top.");
    }
}
