namespace SnakeAndLadderGoF.UI;

public interface IConsole
{
    void Clear();
    void WriteLine(string message);
    void Write(string message);
    string? ReadLine();
    ConsoleColor ForegroundColor { get; set; }
    void ResetColor();
}