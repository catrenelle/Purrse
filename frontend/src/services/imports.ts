import api from './api'
import type { ImportUploadResponse, ImportBatch, ResolveDuplicatesRequest } from '@/types'

export const importsApi = {
  upload: (accountId: string, file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return api.post<ImportUploadResponse>(`/imports/upload?accountId=${accountId}`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  },

  confirmBatch: (batchId: string) =>
    api.post<ImportBatch>(`/imports/batches/${batchId}/confirm`),

  resolveDuplicates: (batchId: string, request: ResolveDuplicatesRequest) =>
    api.post<ImportBatch>(`/imports/batches/${batchId}/resolve-duplicates`, request),

  getBatches: () =>
    api.get<ImportBatch[]>('/imports/batches'),
}
