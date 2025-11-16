using SnakeAndLadderGoF.Core.Commands;
using SnakeAndLadderGoF.Core.Events;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.Squares;

namespace SnakeAndLadderGoF.Core.States;

public class InProgressState : IGameState
{
    public void PlayTurn(Game context)
    {
        new PlayTurnCommand(context).Execute();
    }
}
