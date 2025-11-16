using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Factories;

public interface IGameBoardFactory
{
    GameBoard CreateBoard();
}