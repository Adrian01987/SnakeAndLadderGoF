using SnakeAndLadderGoF.Core.Events;
using SnakeAndLadderGoF.Core.Models;

namespace SnakeAndLadderGoF.Core.States;

public class Game(GameBoard board, List<Player> players, IDie die)
{
    public event EventHandler<GameEventArgs>? GameEvent;
    internal virtual void OnGameEvent(GameEventType eventType, Player? player = null, int? dieRoll = null)
    {
        GameEvent?.Invoke(this, new GameEventArgs(eventType, this, player, dieRoll));
    }
    private IGameState _currentState = new ReadyToStartState();
    private readonly List<Player> _players = players;
    public IReadOnlyList<Player> Players => _players.AsReadOnly();

    private int _currentPlayerIndex = 0;

    public GameBoard Board { get; } = board;
    public IDie Die { get; } = die;
    public bool IsOver => _currentState is GameOverState;

    public Player GetCurrentPlayer() => _players[_currentPlayerIndex];
    public void NextPlayer()
    {
        _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
    }

    public void SetState(IGameState newState)
    {
        _currentState = newState;
    }

    public void PlayTurn()
    {
        _currentState.PlayTurn(this);
    }

    public void Start()
    {
        PlayTurn();
    }
}
