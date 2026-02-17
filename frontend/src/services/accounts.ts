import api from './api'
import type { Account } from '@/types'

export const accountsApi = {
  getAll: () => api.get<Account[]>('/accounts'),
  getById: (id: string) => api.get<Account>(`/accounts/${id}`),
  create: (data: any) => api.post<Account>('/accounts', data),
  update: (id: string, data: any) => api.put<Account>(`/accounts/${id}`, data),
  delete: (id: string) => api.delete(`/accounts/${id}`),
  getBalanceHistory: (id: string, startDate: string, endDate: string) =>
    api.get(`/accounts/${id}/balance-history`, { params: { startDate, endDate } }),
}
