using SnakeAndLadderGoF.Core.Events;

namespace SnakeAndLadderGoF.Core.States;

public class GameOverState : IGameState
{
    public void PlayTurn(Game context)
    {
        context.OnGameEvent(GameEventType.GameOver);
    }
}
