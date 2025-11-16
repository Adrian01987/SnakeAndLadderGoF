namespace SnakeAndLadderGoF.Core.Models;

public class Die : IDie
{
    private static readonly Random _random = new();
    private readonly int _sides;
    public Die(int sides = 6)
    {
        if (sides < 2)
            throw new ArgumentException("Die must have at least two sides.");
        _sides = sides;
    }

    public int Roll() => _random.Next(1, _sides + 1);
}
