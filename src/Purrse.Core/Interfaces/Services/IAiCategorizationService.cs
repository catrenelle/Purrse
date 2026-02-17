using Purrse.Core.DTOs;
using Purrse.Core.Models;

namespace Purrse.Core.Interfaces.Services;

public interface IAiCategorizationService
{
    Task<AiCategorizationSettingsResponse> GetSettingsAsync(Guid userId);
    Task<AiCategorizationSettingsResponse> UpdateSettingsAsync(Guid userId, UpdateAiCategorizationSettingsRequest request);
    Task<OllamaConnectionTestResponse> TestConnectionAsync(Guid userId);
    Task<List<TransactionClassification>> ClassifyTransactionsAsync(Guid userId, List<Transaction> uncategorizedTransactions);
    Task<ClassifyUncategorizedResponse> ClassifyUncategorizedAsync(Guid userId, ClassifyUncategorizedRequest request);
}
