namespace Rezin.Foundation.Logging;

/// <summary>
/// Global logging facade (mirrors ezLog). Multiple writers can be attached;
/// by default nothing is attached until the application registers one.
/// </summary>
public static class Log
{
    private static readonly List<ILogWriter> Writers = new();

    public static LogLevel MinimumLevel { get; set; } = LogLevel.Debug;

    public static void AddWriter(ILogWriter writer) => Writers.Add(writer);
    public static void RemoveWriter(ILogWriter writer) => Writers.Remove(writer);

    public static void Debug(string tag, string message) => Write(LogLevel.Debug, tag, message);
    public static void Info(string tag, string message) => Write(LogLevel.Info, tag, message);
    public static void Warning(string tag, string message) => Write(LogLevel.Warning, tag, message);
    public static void Error(string tag, string message) => Write(LogLevel.Error, tag, message);

    private static void Write(LogLevel level, string tag, string message)
    {
        if (level < MinimumLevel)
        {
            return;
        }

        foreach (var writer in Writers)
        {
            writer.Write(level, tag, message);
        }
    }
}
