using SnakeAndLadderGoF.Core.Builders;
using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.Factories;

public class NormalGameBoardFactory : IGameBoardFactory
{
    public virtual GameBoard CreateBoard()
    {
        var builder = new GameBoardBuilder();
        ConfigureBoard(builder);
        return builder.Build();
    }

    protected virtual void ConfigureBoard(GameBoardBuilder builder)
    {
        builder.WithBoardSize(100)
            .WithSnake(17, 7)
            .WithSnake(54, 34)
            .WithSnake(62, 19)
            .WithSnake(64, 60)
            .WithSnake(87, 24)
            .WithSnake(93, 73)
            .WithSnake(95, 75)
            .WithSnake(99, 78)
            .WithLadder(4, 14)
            .WithLadder(9, 31)
            .WithLadder(20, 38)
            .WithLadder(28, 84)
            .WithLadder(40, 59)
            .WithLadder(51, 67)
            .WithLadder(63, 81)
            .WithLadder(71, 91);
    }
}