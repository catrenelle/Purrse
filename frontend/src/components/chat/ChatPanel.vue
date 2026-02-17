<template>
  <!-- FAB -->
  <v-btn
    icon
    color="primary"
    size="large"
    class="chat-fab"
    elevation="8"
    @click="togglePanel"
  >
    <v-icon>{{ panelOpen ? 'mdi-close' : 'mdi-cat' }}</v-icon>
  </v-btn>

  <!-- Chat Panel -->
  <v-card v-show="panelOpen" class="chat-panel" elevation="12" rounded="lg">
    <!-- Header -->
    <v-toolbar density="compact" color="primary" class="flex-grow-0">
      <v-toolbar-title class="text-body-1 font-weight-medium">{{ chatBotName }}</v-toolbar-title>
      <template v-slot:append>
        <v-menu>
          <template v-slot:activator="{ props }">
            <v-btn icon size="small" v-bind="props">
              <v-icon size="20">mdi-history</v-icon>
              <v-tooltip activator="parent" location="bottom">Conversations</v-tooltip>
            </v-btn>
          </template>
          <v-list density="compact" min-width="240" max-height="320">
            <v-list-item v-if="conversations.length === 0">
              <v-list-item-title class="text-medium-emphasis text-center text-caption">No conversations</v-list-item-title>
            </v-list-item>
            <v-list-item
              v-for="conv in conversations"
              :key="conv.id"
              :active="conv.id === activeConversationId"
              @click="loadConversation(conv.id)"
            >
              <v-list-item-title class="text-body-2 text-truncate">{{ conv.title || 'Untitled' }}</v-list-item-title>
              <v-list-item-subtitle class="text-caption">{{ formatRelativeDate(conv.updatedAt) }}</v-list-item-subtitle>
              <template v-slot:append>
                <v-btn icon="mdi-delete-outline" size="x-small" variant="text" @click.stop="deleteConversation(conv.id)" />
              </template>
            </v-list-item>
          </v-list>
        </v-menu>
        <v-btn icon size="small" @click="startNewChat">
          <v-icon size="20">mdi-plus</v-icon>
          <v-tooltip activator="parent" location="bottom">New Chat</v-tooltip>
        </v-btn>
        <v-btn icon size="small" @click="panelOpen = false">
          <v-icon size="20">mdi-close</v-icon>
        </v-btn>
      </template>
    </v-toolbar>

    <!-- Messages -->
    <div ref="messagesContainer" class="chat-messages">
      <!-- Empty state -->
      <div v-if="messages.length === 0 && !loading" class="d-flex flex-column align-center justify-center" style="height: 100%;">
        <v-icon size="48" color="primary" class="mb-3">mdi-cat</v-icon>
        <p class="text-body-2 text-medium-emphasis mb-4">Ask me about your finances</p>
        <div class="d-flex flex-wrap justify-center ga-2 px-4">
          <v-chip
            v-for="suggestion in suggestions"
            :key="suggestion"
            variant="tonal"
            size="small"
            @click="sendSuggestion(suggestion)"
            class="cursor-pointer"
          >
            {{ suggestion }}
          </v-chip>
        </div>
      </div>

      <!-- Messages list -->
      <div v-else class="pa-3">
        <div v-for="msg in messages" :key="msg.id" class="mb-3">
          <!-- User message -->
          <div v-if="msg.role === 'user'" class="d-flex justify-end">
            <v-card color="primary" variant="flat" class="pa-2 rounded-lg" max-width="85%">
              <div class="text-body-2" style="white-space: pre-wrap;">{{ msg.content }}</div>
            </v-card>
          </div>
          <!-- Assistant message -->
          <div v-else-if="msg.role === 'assistant'" class="d-flex justify-start">
            <div style="max-width: 85%;">
              <ChatToolResult
                v-if="msg.toolResultJson"
                :tool-result-json="msg.toolResultJson"
              />
              <v-card variant="tonal" class="pa-2 rounded-lg">
                <div class="text-body-2" style="white-space: pre-wrap;">{{ msg.content }}</div>
              </v-card>
            </div>
          </div>
        </div>

        <!-- Typing indicator -->
        <div v-if="loading" class="d-flex justify-start mb-3">
          <v-card variant="tonal" class="pa-2 rounded-lg">
            <div class="d-flex align-center ga-2">
              <v-progress-circular indeterminate size="14" width="2" />
              <span class="text-body-2 text-medium-emphasis">Thinking...</span>
            </div>
          </v-card>
        </div>
      </div>
    </div>

    <!-- Input -->
    <div class="chat-input pa-2 border-t">
      <v-textarea
        v-model="inputMessage"
        placeholder="Ask about your finances..."
        variant="outlined"
        density="compact"
        rows="1"
        max-rows="3"
        auto-grow
        hide-details
        :disabled="loading"
        @keydown.enter.exact.prevent="sendMessage"
      >
        <template v-slot:append-inner>
          <v-btn
            icon="mdi-send"
            size="x-small"
            variant="flat"
            color="primary"
            :disabled="!inputMessage.trim() || loading"
            @click="sendMessage"
          />
        </template>
      </v-textarea>
    </div>
  </v-card>
</template>

<script setup lang="ts">
import { ref, nextTick, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { chatApi } from '@/services/chat'
import { aiCategorizationApi } from '@/services/aiCategorization'
import { usePageContext } from '@/composables/usePageContext'
import ChatToolResult from '@/views/chat/ChatToolResult.vue'
import type { ChatConversation, ChatMessage } from '@/types'

const route = useRoute()
const { pageContext, triggerRefresh } = usePageContext()

const panelOpen = ref(false)
const conversations = ref<ChatConversation[]>([])
const messages = ref<ChatMessage[]>([])
const activeConversationId = ref<string | null>(null)
const inputMessage = ref('')
const loading = ref(false)
const messagesContainer = ref<HTMLElement | null>(null)
const conversationsLoaded = ref(false)
const chatBotName = ref('Purrse AI')

let _idCounter = 0
function tempId(): string {
  return `temp-${Date.now()}-${++_idCounter}`
}

const suggestions = [
  'What are my account balances?',
  'Show my spending this month',
  'What did I spend on groceries?',
  'Show my dashboard summary',
]

function buildPageContext(): string {
  // If the current page has pushed rich context, use that
  if (pageContext.value) return pageContext.value

  // Fallback: describe page from route name
  const name = route.name as string | undefined
  const path = route.path

  switch (name) {
    case 'dashboard':
      return 'Dashboard — net worth, recent transactions, spending summary'
    case 'accounts':
      return 'Accounts page — list of all financial accounts'
    case 'account-transactions':
      return `Transactions for account ${route.params.id}`
    case 'transactions':
      return 'All transactions page'
    case 'categories':
      return 'Categories management page'
    case 'payees':
      return 'Payees management page'
    case 'budgets':
      return 'Budgets page'
    case 'scheduled':
      return 'Scheduled transactions page'
    case 'reconciliation':
      return 'Account reconciliation page'
    case 'imports':
      return 'Transaction imports page'
    case 'loans':
      return 'Loans page'
    case 'reports':
      return 'Financial reports page'
    case 'investments':
      return 'Investments page'
    case 'settings':
      return 'Settings page'
    default:
      return `Page: ${path}`
  }
}

function togglePanel() {
  panelOpen.value = !panelOpen.value
  if (panelOpen.value && !conversationsLoaded.value) {
    loadConversations()
    loadChatBotName()
  }
}

async function loadChatBotName() {
  try {
    const { data } = await aiCategorizationApi.getSettings()
    if (data.chatBotName) {
      chatBotName.value = data.chatBotName
    }
  } catch {
    // Default name is fine
  }
}

async function loadConversations() {
  try {
    const { data } = await chatApi.getConversations()
    conversations.value = data
    conversationsLoaded.value = true
  } catch (err) {
    console.error('Failed to load conversations:', err instanceof Error ? err.message : 'Unknown error')
  }
}

async function loadConversation(id: string) {
  try {
    activeConversationId.value = id
    const { data } = await chatApi.getConversation(id)
    messages.value = data.messages
    await scrollToBottom()
  } catch (err) {
    console.error('Failed to load conversation:', err instanceof Error ? err.message : 'Unknown error')
  }
}

function startNewChat() {
  activeConversationId.value = null
  messages.value = []
  inputMessage.value = ''
}

async function sendSuggestion(text: string) {
  inputMessage.value = text
  await sendMessage()
}

async function sendMessage() {
  const text = inputMessage.value.trim()
  if (!text || loading.value) return

  const userMsg: ChatMessage = {
    id: tempId(),
    role: 'user',
    content: text,
    toolResultType: null,
    toolResultJson: null,
    createdAt: new Date().toISOString(),
  }
  messages.value.push(userMsg)
  inputMessage.value = ''
  loading.value = true

  await scrollToBottom()

  try {
    const { data } = await chatApi.sendMessage({
      conversationId: activeConversationId.value ?? undefined,
      message: text,
      pageContext: buildPageContext(),
    })

    if (!activeConversationId.value) {
      activeConversationId.value = data.conversationId
      await loadConversations()
    }

    messages.value.push(data.assistantMessage)

    // If the AI used a tool that modified data, tell the page to reload
    if (data.assistantMessage.toolResultType) {
      triggerRefresh()
    }
  } catch (err: any) {
    messages.value.push({
      id: tempId(),
      role: 'assistant',
      content: err.response?.data?.message || 'Sorry, something went wrong. Please check that Ollama is running and try again.',
      toolResultType: null,
      toolResultJson: null,
      createdAt: new Date().toISOString(),
    })
  } finally {
    loading.value = false
    await scrollToBottom()
  }
}

async function deleteConversation(id: string) {
  try {
    await chatApi.deleteConversation(id)
    conversations.value = conversations.value.filter(c => c.id !== id)
    if (activeConversationId.value === id) {
      startNewChat()
    }
  } catch (err) {
    console.error('Failed to delete conversation:', err instanceof Error ? err.message : 'Unknown error')
  }
}

async function scrollToBottom() {
  await nextTick()
  if (messagesContainer.value) {
    messagesContainer.value.scrollTop = messagesContainer.value.scrollHeight
  }
}

function formatRelativeDate(dateStr: string): string {
  const date = new Date(dateStr)
  const now = new Date()
  const diffMs = now.getTime() - date.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  if (diffMins < 1) return 'Just now'
  if (diffMins < 60) return `${diffMins}m ago`
  if (diffHours < 24) return `${diffHours}h ago`
  if (diffDays < 7) return `${diffDays}d ago`
  return date.toLocaleDateString()
}
</script>

<style scoped>
.chat-fab {
  position: fixed;
  bottom: 24px;
  right: 24px;
  z-index: 1100;
}

.chat-panel {
  position: fixed;
  bottom: 88px;
  right: 24px;
  width: 400px;
  height: 550px;
  z-index: 1099;
  display: flex;
  flex-direction: column;
}

.chat-messages {
  flex: 1;
  overflow-y: auto;
  min-height: 0;
}

.chat-input {
  flex-shrink: 0;
}
</style>
