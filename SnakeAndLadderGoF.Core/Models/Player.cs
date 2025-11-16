namespace SnakeAndLadderGoF.Core.Models;

public class Player
{
    public string Name { get; set; }
    public int Position { get; internal set; }
    public char Symbol { get; }

    public Player(string name, char symbol) 
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Name = name;
        Symbol = symbol;
        Position = 0;
    }
}
