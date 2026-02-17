import api from './api'
import type { SpendingByCategoryReport, IncomeVsExpenseReport, NetWorthReport, CashFlowReport } from '@/types'

export const reportsApi = {
  spendingByCategory: (startDate: string, endDate: string, accountIds?: string[]) =>
    api.get<SpendingByCategoryReport>('/reports/spending-by-category', {
      params: { startDate, endDate, accountIds },
      paramsSerializer: { indexes: null },
    }),

  incomeVsExpense: (startDate: string, endDate: string, accountIds?: string[]) =>
    api.get<IncomeVsExpenseReport>('/reports/income-vs-expense', {
      params: { startDate, endDate, accountIds },
      paramsSerializer: { indexes: null },
    }),

  netWorth: (startDate: string, endDate: string, accountIds?: string[]) =>
    api.get<NetWorthReport>('/reports/net-worth', {
      params: { startDate, endDate, accountIds },
      paramsSerializer: { indexes: null },
    }),

  cashFlow: (startDate: string, endDate: string, accountIds?: string[]) =>
    api.get<CashFlowReport>('/reports/cash-flow', {
      params: { startDate, endDate, accountIds },
      paramsSerializer: { indexes: null },
    }),
}
