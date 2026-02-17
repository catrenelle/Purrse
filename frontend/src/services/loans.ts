import api from './api'
import type { LoanDefaults, LoanDetail, PayoffScenario } from '@/types'

export const loansApi = {
  getLoanDetail: (accountId: string) =>
    api.get<LoanDetail>(`/loans/${accountId}/amortization`),

  getLoanDefaults: (accountId: string) =>
    api.get<LoanDefaults>(`/loans/${accountId}/defaults`),

  createLoanDetail: (accountId: string, data: any) =>
    api.post<LoanDetail>(`/loans/${accountId}`, data),

  updateLoanDetail: (accountId: string, data: any) =>
    api.put<LoanDetail>(`/loans/${accountId}`, data),

  calculatePayoff: (accountId: string, data: { extraMonthlyPayment?: number; lumpSumPayment?: number; lumpSumDate?: string }) =>
    api.post<PayoffScenario>(`/loans/${accountId}/payoff-scenario`, data),
}
