namespace SnakeAndLadderGoF.UI;

public class SystemConsole : IConsole
{
    public ConsoleColor ForegroundColor
    {
        get => Console.ForegroundColor;
        set => Console.ForegroundColor = value;
    }

    public void Clear() => Console.Clear();
    public string? ReadLine() => Console.ReadLine();
    public void ResetColor() => Console.ResetColor();
    public void Write(string message) => Console.Write(message);
    public void WriteLine(string message) => Console.WriteLine(message);
}