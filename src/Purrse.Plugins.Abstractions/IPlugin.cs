namespace Purrse.Plugins.Abstractions;

public interface IPlugin
{
    string Id { get; }
    string Name { get; }
    string Version { get; }
    string Description { get; }
    Task InitializeAsync(IPluginContext context);
    Task ShutdownAsync();
}
