using SnakeAndLadderGoF.Core.Builders;

namespace SnakeAndLadderGoF.Core.Factories;

public class ChaoticGameBoardFactory : NormalGameBoardFactory
{
    protected override void ConfigureBoard(GameBoardBuilder builder)
    {
        base.ConfigureBoard(builder);

        builder
            .WithSnake(36, 6)
            .WithSnake(48, 26)
            .WithSnake(80, 58)
            .WithLadder(2, 23)
            .WithLadder(25, 45)
            .WithLadder(50, 92);
    }
}