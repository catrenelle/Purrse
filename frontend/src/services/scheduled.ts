import api from './api'
import type { ScheduledTransaction } from '@/types'

export const scheduledApi = {
  getAll: () =>
    api.get<ScheduledTransaction[]>('/scheduled-transactions'),

  getById: (id: string) =>
    api.get<ScheduledTransaction>(`/scheduled-transactions/${id}`),

  create: (data: any) =>
    api.post<ScheduledTransaction>('/scheduled-transactions', data),

  update: (id: string, data: any) =>
    api.put<ScheduledTransaction>(`/scheduled-transactions/${id}`, data),

  delete: (id: string) =>
    api.delete(`/scheduled-transactions/${id}`),

  skip: (id: string) =>
    api.post<ScheduledTransaction>(`/scheduled-transactions/${id}/skip`),

  postNow: (id: string) =>
    api.post(`/scheduled-transactions/${id}/post-now`),
}
