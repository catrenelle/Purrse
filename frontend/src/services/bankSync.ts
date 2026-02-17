import api from './api'
import type {
  SyncConnection,
  LinkedAccountInfo,
  DiscoveredAccount,
  SyncResult,
  SyncLogEntry,
  CreateLinkTokenResponse,
  PlaidCredentials
} from '@/types'

export const bankSyncApi = {
  getPlaidCredentials: () =>
    api.get<PlaidCredentials>('/bank-sync/plaid/credentials'),

  savePlaidCredentials: (data: { clientId: string; secret: string; environment: string }) =>
    api.post<PlaidCredentials>('/bank-sync/plaid/credentials', data),

  getConnections: () =>
    api.get<SyncConnection[]>('/bank-sync/connections'),

  getConnection: (id: string) =>
    api.get<SyncConnection>(`/bank-sync/connections/${id}`),

  updateConnection: (id: string, data: { isActive: boolean; syncIntervalMinutes: number }) =>
    api.put<SyncConnection>(`/bank-sync/connections/${id}`, data),

  deleteConnection: (id: string) =>
    api.delete(`/bank-sync/connections/${id}`),

  createLinkToken: () =>
    api.post<CreateLinkTokenResponse>('/bank-sync/plaid/create-link-token'),

  completePlaidLink: (publicToken: string) =>
    api.post<SyncConnection>('/bank-sync/plaid/complete-link', { publicToken }),

  connectSimpleFin: (setupToken: string) =>
    api.post<SyncConnection[]>('/bank-sync/simplefin/connect', { setupToken }),

  discoverAccounts: (connectionId: string) =>
    api.get<DiscoveredAccount[]>(`/bank-sync/connections/${connectionId}/discover-accounts`),

  linkAccount: (connectionId: string, data: { linkedAccountId: string; accountId: string | null; autoCreate: boolean }) =>
    api.post<LinkedAccountInfo>(`/bank-sync/connections/${connectionId}/link-account`, data),

  updateLinkedAccount: (linkedAccountId: string, data: { accountId: string | null; isEnabled: boolean }) =>
    api.put<LinkedAccountInfo>(`/bank-sync/linked-accounts/${linkedAccountId}`, data),

  resetSync: (connectionId: string) =>
    api.post(`/bank-sync/connections/${connectionId}/reset-sync`),

  syncNow: (connectionId: string) =>
    api.post(`/bank-sync/connections/${connectionId}/sync-now`),

  syncAll: () =>
    api.post('/bank-sync/sync-all'),

  getSyncLogs: (connectionId?: string, limit = 50) =>
    api.get<SyncLogEntry[]>('/bank-sync/sync-logs', {
      params: { connectionId, limit }
    }),
}
