using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Squares;

public interface ISquare
{
    int Position { get; }
    void LandOn(Player player);
}
