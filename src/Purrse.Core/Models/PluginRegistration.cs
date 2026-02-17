namespace Purrse.Core.Models;

public class PluginRegistration
{
    public Guid Id { get; set; }
    public string PluginId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string EntryAssembly { get; set; } = string.Empty;
    public string EntryType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public DateTime InstalledAt { get; set; } = DateTime.UtcNow;

    public ICollection<PluginConfiguration> Configurations { get; set; } = new List<PluginConfiguration>();
}
