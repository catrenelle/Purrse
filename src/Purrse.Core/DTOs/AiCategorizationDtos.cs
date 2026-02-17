using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

// Settings
public record AiCategorizationSettingsResponse(
    bool IsEnabled,
    string OllamaUrl,
    string ModelName,
    double ConfidenceThreshold,
    int TimeoutSeconds,
    bool UpdatePayeeDefaults,
    bool IsChatEnabled,
    string? SystemPrompt,
    string? UserPromptTemplate,
    int ChatContextSize,
    string? ChatBotName);

public record UpdateAiCategorizationSettingsRequest(
    bool IsEnabled,
    string OllamaUrl,
    string ModelName,
    double ConfidenceThreshold,
    int TimeoutSeconds,
    bool UpdatePayeeDefaults,
    bool IsChatEnabled,
    string? SystemPrompt,
    string? UserPromptTemplate,
    int ChatContextSize,
    string? ChatBotName);

// Connection test
public record OllamaConnectionTestResponse(
    bool Success,
    string? ErrorMessage,
    List<string>? AvailableModels);

// Ollama API communication (internal)
public record OllamaChatRequest(string Model, List<OllamaChatMessage> Messages, bool Stream, string Format);
public record OllamaChatMessage(string Role, string Content);
public record OllamaChatResponse(OllamaChatMessage? Message, bool Done);
public record OllamaTagsResponse(List<OllamaModelInfo>? Models);
public record OllamaModelInfo(string Name, string? Model);

// Classify uncategorized (manual trigger from Transactions screen)
public record ClassifyUncategorizedRequest(
    Guid? AccountId,
    DateTime? StartDate,
    DateTime? EndDate,
    string? SearchText,
    TransactionStatus? Status);

public record ClassifyUncategorizedResponse(
    int TotalUncategorized,
    int Classified,
    int Skipped);

// Classification result
public record TransactionClassification(int TransactionIndex, Guid? CategoryId, string? CategoryName, double Confidence);
