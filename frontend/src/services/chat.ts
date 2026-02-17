import api from './api'
import type { ChatConversation, ChatConversationDetail, SendChatMessageResponse } from '@/types'

export const chatApi = {
  sendMessage: (data: { conversationId?: string; message: string; pageContext?: string }) =>
    api.post<SendChatMessageResponse>('/chat/send', data),

  getConversations: () =>
    api.get<ChatConversation[]>('/chat/conversations'),

  getConversation: (id: string) =>
    api.get<ChatConversationDetail>(`/chat/conversations/${id}`),

  deleteConversation: (id: string) =>
    api.delete(`/chat/conversations/${id}`),
}
