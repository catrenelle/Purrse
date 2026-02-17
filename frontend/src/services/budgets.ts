import api from './api'
import type { Budget, BudgetItem } from '@/types'

export const budgetsApi = {
  getByMonth: (year: number, month: number) =>
    api.get<Budget>(`/budgets/${year}/${month}`),

  create: (data: { year: number; month: number; notes?: string; items: { categoryId: string; budgetedAmount: number }[] }) =>
    api.post<Budget>('/budgets', data),

  update: (id: string, data: { notes?: string; items: { categoryId: string; budgetedAmount: number }[] }) =>
    api.put<Budget>(`/budgets/${id}`, data),

  delete: (id: string) =>
    api.delete(`/budgets/${id}`),

  getActuals: (id: string) =>
    api.get<BudgetItem[]>(`/budgets/${id}/actual`),
}
