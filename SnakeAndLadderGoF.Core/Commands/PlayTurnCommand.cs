using SnakeAndLadderGoF.Core.Events;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.Squares;
using SnakeAndLadderGoF.Core.States;

namespace SnakeAndLadderGoF.Core.Commands;

public class PlayTurnCommand(Game context) : ICommand
{
    private readonly Game _context = context;

    public void Execute()
    {
        Player currentPlayer = _context.GetCurrentPlayer();
        _context.OnGameEvent(GameEventType.TurnStart, currentPlayer);

        int roll = _context.Die.Roll();

        int targetPosition = _context.Board.GetTargetPosition(currentPlayer.Position, roll);

        int positionBeforeSpecial = targetPosition;
        currentPlayer.Position = targetPosition;
        _context.OnGameEvent(GameEventType.PlayerMoved, currentPlayer, roll);

        ISquare finalSquare = _context.Board.GetSquare(currentPlayer.Position);
        finalSquare.LandOn(currentPlayer);

        if (currentPlayer.Position != positionBeforeSpecial)
        {
            _context.OnGameEvent(GameEventType.PlayerLandedOnSpecial, currentPlayer);
        }

        if (currentPlayer.Position == _context.Board.Size)
        {
            _context.OnGameEvent(GameEventType.GameWon, currentPlayer);
            _context.SetState(new GameOverState());
            //_context.PlayTurn();
        }
        else
        {
            _context.OnGameEvent(GameEventType.TurnEnded);
            _context.NextPlayer();
        }
    }
}
