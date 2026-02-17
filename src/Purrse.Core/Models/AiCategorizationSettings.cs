namespace Purrse.Core.Models;

public class AiCategorizationSettings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public bool IsEnabled { get; set; }
    public string OllamaUrl { get; set; } = "http://localhost:11434";
    public string ModelName { get; set; } = "llama3.1:8b";
    public double ConfidenceThreshold { get; set; } = 0.7;
    public int TimeoutSeconds { get; set; } = 30;
    public bool UpdatePayeeDefaults { get; set; } = true;
    public bool IsChatEnabled { get; set; }
    public string? SystemPrompt { get; set; }
    public string? UserPromptTemplate { get; set; }
    public int ChatContextSize { get; set; } = 16384;
    public string? ChatBotName { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
