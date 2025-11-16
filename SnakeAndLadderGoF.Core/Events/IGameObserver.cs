namespace SnakeAndLadderGoF.Core.Events;

public interface IGameObserver
{
    void Update(GameEventArgs eventArgs);
}
