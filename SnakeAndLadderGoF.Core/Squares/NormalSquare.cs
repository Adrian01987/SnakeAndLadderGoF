using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Squares;

public class NormalSquare(int position) : ISquare
{
    public int Position { get; } = position;

    public void LandOn(Player player)
    {
    }
}
