using SnakeAndLadderGoF.Core.Events;

namespace SnakeAndLadderGoF.Core.States;

public class ReadyToStartState : IGameState
{
    public void PlayTurn(Game context)
    {
        context.OnGameEvent(GameEventType.GameStarted);
        context.SetState(new InProgressState());
        //context.PlayTurn();
    }
}
