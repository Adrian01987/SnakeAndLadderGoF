using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Squares;

public class SnakeSquare(ISquare square, int tail) : SquareDecorator(square)
{
    private readonly int _tail = tail;
    public int Tail => _tail;
    public override void LandOn(Player player)
    {
        base.LandOn(player);
        player.Position = _tail;
    }
}
