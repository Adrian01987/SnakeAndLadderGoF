using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.States;

namespace SnakeAndLadderGoF.Core.Events;

public class GameEventArgs(GameEventType eventType, Game game, Player? player = null, int? dieRoll = null) : EventArgs
{
    public GameEventType EventType { get; } = eventType;
    public Player? Player { get; } = player;
    public int? DieRoll { get; } = dieRoll;
    public Game Game { get; } = game;
}
