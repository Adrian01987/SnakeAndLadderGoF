using SnakeAndLadderGoF.Core.Squares;

namespace SnakeAndLadderGoF.Core.Factories;

public class SquareFactory
{
    public static ISquare CreateSquare(int position, IReadOnlyDictionary<int, int> snakes, IReadOnlyDictionary<int, int> ladders)
    {
        // Start with the base component.
        ISquare square = new NormalSquare(position);

        // Check if this position is a decorator's target.
        if (snakes.ContainsKey(position))
        {
            // If it's a snake head, wrap the square with a SnakeSquare decorator.
            square = new SnakeSquare(square, snakes[position]);
        }
        else if (ladders.ContainsKey(position))
        {
            // If it's a ladder bottom, wrap it with a LadderSquare decorator.
            square = new LadderSquare(square, ladders[position]);
        }

        return square;
    }
}
