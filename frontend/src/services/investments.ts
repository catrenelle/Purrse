import api from './api'
import type { InvestmentHolding, InvestmentPerformance, CreateInvestmentHoldingRequest, UpdateInvestmentHoldingRequest } from '@/types'

export const investmentsApi = {
  getHoldings: (accountId: string) =>
    api.get<InvestmentHolding[]>(`/investments/${accountId}/holdings`),

  getPerformance: (accountId: string) =>
    api.get<InvestmentPerformance>(`/investments/${accountId}/performance`),

  createHolding: (accountId: string, data: CreateInvestmentHoldingRequest) =>
    api.post<InvestmentHolding>(`/investments/${accountId}/holdings`, data),

  updateHolding: (accountId: string, holdingId: string, data: UpdateInvestmentHoldingRequest) =>
    api.put<InvestmentHolding>(`/investments/${accountId}/holdings/${holdingId}`, data),

  deleteHolding: (accountId: string, holdingId: string) =>
    api.delete(`/investments/${accountId}/holdings/${holdingId}`),
}
