import api from './api'
import type { Category, CategoryTree } from '@/types'

export const categoriesApi = {
  getAll: () => api.get<Category[]>('/categories'),
  getTree: () => api.get<CategoryTree[]>('/categories/tree'),
  create: (data: any) => api.post<Category>('/categories', data),
  update: (id: string, data: any) => api.put<Category>(`/categories/${id}`, data),
  delete: (id: string) => api.delete(`/categories/${id}`),
}
