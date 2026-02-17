namespace Purrse.Core.DTOs;

public record PluginResponse(
    Guid Id,
    string PluginId,
    string Name,
    string Version,
    bool IsEnabled,
    DateTime InstalledAt,
    List<string> Capabilities,
    Dictionary<string, string> Configuration
);

public record PluginConfigurationRequest(Dictionary<string, string> Settings);
