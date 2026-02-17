import api from './api'
import type { Transaction, PagedResult } from '@/types'

export const transactionsApi = {
  getByAccount: (accountId: string, page = 1, pageSize = 50) =>
    api.get<PagedResult<Transaction>>(`/transactions/account/${accountId}`, { params: { page, pageSize } }),
  getById: (id: string) => api.get<Transaction>(`/transactions/${id}`),
  create: (data: any) => api.post<Transaction>('/transactions', data),
  update: (id: string, data: any) => api.put<Transaction>(`/transactions/${id}`, data),
  delete: (id: string) => api.delete(`/transactions/${id}`),
  search: (data: any) => api.post<PagedResult<Transaction>>('/transactions/search', data),
  createTransfer: (data: any) => api.post('/transactions/transfer', data),
  void: (id: string) => api.post(`/transactions/${id}/void`),
}
