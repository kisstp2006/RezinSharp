namespace Rezin.Foundation.Logging;

public sealed class ConsoleLogWriter : ILogWriter
{
    public void Write(LogLevel level, string tag, string message)
    {
        var color = level switch
        {
            LogLevel.Debug => ConsoleColor.DarkGray,
            LogLevel.Info => ConsoleColor.Gray,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            _ => ConsoleColor.White,
        };

        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine($"[{level,-7}] [{tag}] {message}");
        Console.ForegroundColor = previous;
    }
}
