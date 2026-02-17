namespace Purrse.Plugins.Abstractions;

public interface ITransactionCategorizer : IPlugin
{
    Task<string?> CategorizeAsync(string payeeName, decimal amount, string? memo);
}
