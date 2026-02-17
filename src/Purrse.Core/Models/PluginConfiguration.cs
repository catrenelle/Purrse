namespace Purrse.Core.Models;

public class PluginConfiguration
{
    public Guid Id { get; set; }
    public Guid PluginRegistrationId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public PluginRegistration PluginRegistration { get; set; } = null!;
}
