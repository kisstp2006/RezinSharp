namespace Rezin.Foundation.Logging;

public interface ILogWriter
{
    void Write(LogLevel level, string tag, string message);
}
