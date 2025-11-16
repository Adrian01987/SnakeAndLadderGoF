namespace SnakeAndLadderGoF.Core.Events;

public enum GameEventType
{
    GameStarted,
    TurnStart,
    PlayerMoved,
    PlayerLandedOnSpecial,
    TurnEnded,
    GameWon,
    GameOver
}
