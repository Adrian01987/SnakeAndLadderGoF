using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Squares;

public class SquareDecorator(ISquare square) : ISquare
{
    protected readonly ISquare _wrappedSquare = square;
    public int Position => _wrappedSquare.Position;

    public virtual void LandOn(Player player)
    {
        _wrappedSquare.LandOn(player);
    }
}
