using Purrse.Plugins.Abstractions.Models;

namespace Purrse.Plugins.Abstractions;

public interface IAccountSyncProvider : IPlugin
{
    Task<List<SyncAccount>> GetAccountsAsync(Dictionary<string, string> configuration);
    Task<ParseResult> SyncTransactionsAsync(string accountId, DateTime startDate, DateTime endDate, Dictionary<string, string> configuration);
}
