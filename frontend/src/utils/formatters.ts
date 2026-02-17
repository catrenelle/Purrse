import { format, parseISO } from 'date-fns'

export function formatCurrency(amount: number): string {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount)
}

export function formatDate(date: string): string {
  return format(parseISO(date.split('T')[0]), 'MM/dd/yyyy')
}

export function formatDateTime(date: string): string {
  return format(parseISO(date), 'MM/dd/yyyy h:mm a')
}

export function formatPercent(value: number): string {
  return `${value >= 0 ? '+' : ''}${value.toFixed(1)}%`
}

export function accountTypeLabel(type: string): string {
  const labels: Record<string, string> = {
    Checking: 'Checking',
    Savings: 'Savings',
    CreditCard: 'Credit Card',
    AutoLoan: 'Auto Loan',
    PersonalLoan: 'Personal Loan',
    Mortgage: 'Mortgage',
    LineOfCredit: 'Line of Credit',
    Retirement401k: '401(k)',
    IRA: 'IRA',
    Brokerage: 'Brokerage',
    Cash: 'Cash',
  }
  return labels[type] || type
}

export function accountTypeIcon(type: string): string {
  const icons: Record<string, string> = {
    Checking: 'mdi-bank',
    Savings: 'mdi-piggy-bank',
    CreditCard: 'mdi-credit-card',
    AutoLoan: 'mdi-car',
    PersonalLoan: 'mdi-cash-multiple',
    Mortgage: 'mdi-home',
    LineOfCredit: 'mdi-credit-card-outline',
    Retirement401k: 'mdi-chart-line',
    IRA: 'mdi-chart-areaspline',
    Brokerage: 'mdi-finance',
    Cash: 'mdi-cash',
  }
  return icons[type] || 'mdi-bank'
}
