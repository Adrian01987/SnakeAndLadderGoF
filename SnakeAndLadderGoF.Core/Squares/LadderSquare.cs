using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Squares;

public class LadderSquare(ISquare square, int top) : SquareDecorator(square)
{
    private readonly int _top = top;
    public int Top => _top;
    public override void LandOn(Player player)
    {
        base.LandOn(player);
        player.Position = _top;
    }
}
