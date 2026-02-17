namespace Purrse.Plugins.Abstractions;

public interface IPluginContext
{
    string PluginDataDirectory { get; }
    IServiceProvider Services { get; }
    void Log(string message, LogLevel level = LogLevel.Information);
}

public enum LogLevel
{
    Debug,
    Information,
    Warning,
    Error
}
