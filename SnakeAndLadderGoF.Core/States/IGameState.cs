namespace SnakeAndLadderGoF.Core.States;

public interface IGameState
{
    void PlayTurn(Game context);
}
