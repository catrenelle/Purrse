using Purrse.Plugins.Abstractions.Models;

namespace Purrse.Plugins.Abstractions;

public interface IBankImporter : IPlugin
{
    string BankName { get; }
    IReadOnlyList<ConfigurationField> RequiredConfiguration { get; }
    Task<ParseResult> ImportAsync(Dictionary<string, string> configuration);
}
