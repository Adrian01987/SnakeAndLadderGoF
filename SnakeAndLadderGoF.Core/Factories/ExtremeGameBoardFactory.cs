using SnakeAndLadderGoF.Core.Builders;

namespace SnakeAndLadderGoF.Core.Factories;

public class ExtremeGameBoardFactory : ChaoticGameBoardFactory
{
    protected override void ConfigureBoard(GameBoardBuilder builder)
    {
        base.ConfigureBoard(builder);

        builder
            .WithSnake(33, 12)
            .WithSnake(57, 37)
            .WithSnake(88, 68)
            .WithSnake(96, 46)
            .WithLadder(5, 27)
            .WithLadder(32, 52)
            .WithLadder(61, 82)
            .WithLadder(70, 89);
    }
}