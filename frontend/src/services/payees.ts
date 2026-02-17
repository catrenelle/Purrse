import api from './api'
import type { Payee, CreatePayeeRequest, UpdatePayeeRequest } from '@/types'

export const payeesApi = {
  getAll: () => api.get<Payee[]>('/payees'),
  getById: (id: string) => api.get<Payee>(`/payees/${id}`),
  create: (data: CreatePayeeRequest) => api.post<Payee>('/payees', data),
  update: (id: string, data: UpdatePayeeRequest) => api.put<Payee>(`/payees/${id}`, data),
  delete: (id: string) => api.delete(`/payees/${id}`),
  addAlias: (payeeId: string, alias: string) => api.post(`/payees/${payeeId}/aliases`, { alias }),
  removeAlias: (payeeId: string, aliasId: string) => api.delete(`/payees/${payeeId}/aliases/${aliasId}`),
}
