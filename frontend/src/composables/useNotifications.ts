import { ref, computed } from 'vue'
import { HubConnectionBuilder, HubConnection, LogLevel } from '@microsoft/signalr'
import { useAuthStore } from '@/stores/auth'
import type { AppNotification, FileImportNotification, BankSyncNotification, AiClassificationNotification } from '@/types'

const notifications = ref<AppNotification[]>([])
const isConnected = ref(false)
let connection: HubConnection | null = null

const unreadCount = computed(() => notifications.value.filter(n => !n.read).length)

function connect() {
  if (connection) return

  const authStore = useAuthStore()

  connection = new HubConnectionBuilder()
    .withUrl('/hubs/notifications', {
      accessTokenFactory: () => authStore.token || ''
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()

  connection.on('FileImportReady', (data: FileImportNotification) => {
    notifications.value.unshift({
      id: crypto.randomUUID(),
      type: 'FileImportReady',
      data,
      timestamp: new Date().toISOString(),
      read: false
    })
  })

  connection.on('BankSyncComplete', (data: BankSyncNotification) => {
    notifications.value.unshift({
      id: crypto.randomUUID(),
      type: 'BankSyncComplete',
      data,
      timestamp: new Date().toISOString(),
      read: false
    })
  })

  connection.on('AiClassificationComplete', (data: AiClassificationNotification) => {
    notifications.value.unshift({
      id: crypto.randomUUID(),
      type: 'AiClassificationComplete',
      data,
      timestamp: new Date().toISOString(),
      read: false
    })
  })

  connection.onclose(() => {
    isConnected.value = false
  })

  connection.onreconnected(() => {
    isConnected.value = true
  })

  connection.start()
    .then(() => { isConnected.value = true })
    .catch(() => { isConnected.value = false })
}

function disconnect() {
  if (connection) {
    connection.stop()
    connection = null
  }
  isConnected.value = false
  notifications.value = []
}

function markAsRead(id: string) {
  const notification = notifications.value.find(n => n.id === id)
  if (notification) notification.read = true
}

function markAllAsRead() {
  notifications.value.forEach(n => { n.read = true })
}

function clearAll() {
  notifications.value = []
}

export function useNotifications() {
  return {
    notifications,
    unreadCount,
    isConnected,
    connect,
    disconnect,
    markAsRead,
    markAllAsRead,
    clearAll
  }
}
