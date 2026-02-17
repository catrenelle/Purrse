import api from './api'
import type { ReconciliationResponse, StartReconciliationRequest } from '@/types'

export const reconciliationApi = {
  start: (accountId: string, data: StartReconciliationRequest) =>
    api.post<ReconciliationResponse>(`/reconciliation/${accountId}/start`, data),
  complete: (accountId: string, reconciliationId: string) =>
    api.post(`/reconciliation/${accountId}/complete`, null, { params: { reconciliationId } }),
  cancel: (accountId: string, reconciliationId: string) =>
    api.post(`/reconciliation/${accountId}/cancel`, null, { params: { reconciliationId } }),
}
