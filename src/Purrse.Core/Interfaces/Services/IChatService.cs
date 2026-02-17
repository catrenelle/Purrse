using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IChatService
{
    Task<SendChatMessageResponse> SendMessageAsync(Guid userId, SendChatMessageRequest request);
    Task<List<ChatConversationResponse>> GetConversationsAsync(Guid userId);
    Task<ChatConversationDetailResponse?> GetConversationAsync(Guid userId, Guid conversationId);
    Task DeleteConversationAsync(Guid userId, Guid conversationId);
}
