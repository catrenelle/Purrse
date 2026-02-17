export interface AuthResponse {
  token: string
  refreshToken: string
  expiresAt: string
  username: string
  displayName: string | null
}

export interface UserProfile {
  username: string
  displayName: string | null
  email: string
  createdAt: string
  lastLoginAt: string | null
}

export interface UpdateProfileRequest {
  displayName?: string | null
  email?: string
}

export interface ChangePasswordRequest {
  currentPassword: string
  newPassword: string
}

export interface Account {
  id: string
  name: string
  type: AccountType
  institution: string | null
  accountNumber: string | null
  balance: number
  creditLimit: number | null
  interestRate: number | null
  isActive: boolean
  isClosed: boolean
  notes: string | null
  sortOrder: number
  createdAt: string
  hasLoanDetail: boolean
}

export interface AccountSummary {
  id: string
  name: string
  type: AccountType
  institution: string | null
  balance: number
  creditLimit: number | null
}

export type AccountType = 'Checking' | 'Savings' | 'CreditCard' | 'AutoLoan' | 'PersonalLoan' | 'Mortgage' | 'LineOfCredit' | 'Retirement401k' | 'IRA' | 'Brokerage' | 'Cash'

export interface Transaction {
  id: string
  accountId: string
  accountName: string | null
  date: string
  amount: number
  payeeId: string | null
  payeeName: string | null
  categoryId: string | null
  categoryName: string | null
  memo: string | null
  referenceNumber: string | null
  checkNumber: string | null
  type: TransactionType
  status: TransactionStatus
  isVoid: boolean
  transferTransactionId: string | null
  importBatchId: string | null
  splits: TransactionSplit[] | null
  createdAt: string
}

export type TransactionType = 'Debit' | 'Credit' | 'Transfer'
export type TransactionStatus = 'Uncleared' | 'Cleared' | 'Reconciled'

export interface TransactionSplit {
  id: string
  categoryId: string | null
  categoryName: string | null
  amount: number
  memo: string | null
}

export interface Category {
  id: string
  name: string
  type: CategoryType
  parentId: string | null
  parentName: string | null
  sortOrder: number
  isSystem: boolean
  isActive: boolean
}

export interface CategoryTree {
  id: string
  name: string
  type: CategoryType
  sortOrder: number
  isSystem: boolean
  isActive: boolean
  children: CategoryTree[]
}

export type CategoryType = 'Income' | 'Expense' | 'Transfer'

export interface PayeeAlias {
  id: string
  alias: string
}

export interface Payee {
  id: string
  name: string
  defaultCategoryId: string | null
  defaultCategoryName: string | null
  isActive: boolean
  aliases: PayeeAlias[]
}

export interface Budget {
  id: string
  year: number
  month: number
  notes: string | null
  items: BudgetItem[]
  createdAt: string
}

export interface BudgetItem {
  id: string
  categoryId: string
  categoryName: string
  budgetedAmount: number
  actualAmount: number
}

export interface ScheduledTransaction {
  id: string
  accountId: string
  accountName: string
  amount: number
  payeeName: string | null
  categoryId: string | null
  categoryName: string | null
  memo: string | null
  type: TransactionType
  frequency: Frequency
  nextDueDate: string
  endDate: string | null
  autoPost: boolean
  reminderDaysBefore: number
  isActive: boolean
}

export type Frequency = 'Daily' | 'Weekly' | 'BiWeekly' | 'SemiMonthly' | 'Monthly' | 'Quarterly' | 'SemiAnnually' | 'Annually'

export interface DashboardData {
  netWorth: number
  totalAssets: number
  totalLiabilities: number
  accounts: AccountSummary[]
  recentTransactions: Transaction[]
  spendingSummary: SpendingSummary
  upcomingBills: UpcomingBill[]
}

export interface SpendingSummary {
  thisMonth: number
  lastMonth: number
  changePercent: number
  topCategories: CategorySpending[]
}

export interface CategorySpending {
  categoryName: string
  amount: number
  percentage: number
  parentCategoryName: string | null
}

export interface UpcomingBill {
  id: string
  payeeName: string
  amount: number
  dueDate: string
  accountName: string
  autoPost: boolean
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export interface LoanDetail {
  id: string
  accountId: string
  accountName: string
  originalBalance: number
  currentBalance: number
  interestRate: number
  termMonths: number
  monthlyPayment: number
  originationDate: string
  maturityDate: string
  escrowAmount: number | null
  extraPayment: number | null
  amortizationSchedule: AmortizationEntry[]
}

export interface AmortizationEntry {
  paymentNumber: number
  paymentDate: string
  paymentAmount: number
  principalAmount: number
  interestAmount: number
  escrowAmount: number | null
  remainingBalance: number
}

export interface PayoffScenario {
  originalPayoffDate: string
  newPayoffDate: string
  totalInterestOriginal: number
  totalInterestNew: number
  interestSaved: number
  monthsSaved: number
  newSchedule: AmortizationEntry[]
}

export interface LoanDefaults {
  originalBalance: number
  interestRate: number
  termMonths: number
  hasSyncData: boolean
}

export interface ImportUploadResponse {
  batchId: string
  totalTransactions: number
  newTransactions: number
  possibleDuplicates: number
  previews: ImportPreview[]
}

export interface ImportPreview {
  index: number
  date: string
  amount: number
  payeeName: string | null
  memo: string | null
  fitId: string | null
  duplicateMatch: DuplicateMatch | null
}

export interface DuplicateMatch {
  existingTransactionId: string
  confidence: number
  matchReason: string
}

export interface ImportBatch {
  id: string
  accountId: string
  accountName: string
  fileName: string
  fileType: string
  totalCount: number
  importedCount: number
  duplicateCount: number
  skippedCount: number
  mergedCount: number
  status: string
  importedAt: string
}

export type DuplicateAction = 'Import' | 'Skip' | 'Merge'

export interface DuplicateResolution {
  index: number
  action: DuplicateAction
}

export interface ResolveDuplicatesRequest {
  resolutions: DuplicateResolution[]
}

// Reports
export interface SpendingByCategoryReport {
  startDate: string
  endDate: string
  totalSpending: number
  categories: CategorySpending[]
}

export interface IncomeVsExpenseReport {
  startDate: string
  endDate: string
  months: MonthlyIncomeExpense[]
}

export interface MonthlyIncomeExpense {
  year: number
  month: number
  income: number
  expenses: number
  net: number
}

export interface NetWorthReport {
  entries: NetWorthEntry[]
}

export interface NetWorthEntry {
  date: string
  assets: number
  liabilities: number
  netWorth: number
}

export interface CashFlowReport {
  startDate: string
  endDate: string
  totalInflow: number
  totalOutflow: number
  netCashFlow: number
  entries: CashFlowEntry[]
}

export interface CashFlowEntry {
  date: string
  inflow: number
  outflow: number
  net: number
}

// Investments
export interface InvestmentHolding {
  id: string
  symbol: string
  securityName: string
  shares: number
  costBasis: number
  currentPrice: number
  marketValue: number
  gainLoss: number
  gainLossPercent: number
  asOfDate: string
}

export interface InvestmentPerformance {
  totalMarketValue: number
  totalCostBasis: number
  totalGainLoss: number
  totalGainLossPercent: number
  holdings: InvestmentHolding[]
}

export interface CreateInvestmentHoldingRequest {
  symbol: string
  securityName: string
  securityType?: string | null
  shares: number
  costBasis: number
  currentPrice?: number | null
}

export interface UpdateInvestmentHoldingRequest {
  shares: number
  costBasis: number
  currentPrice?: number | null
}

// Reconciliation
export interface ReconciliationResponse {
  id: string
  accountId: string
  statementDate: string
  statementBalance: number
  clearedBalance: number
  difference: number
  isCompleted: boolean
  unclearedTransactions: Transaction[]
}

export interface StartReconciliationRequest {
  statementDate: string
  statementBalance: number
}

// Payee requests
export interface CreatePayeeRequest {
  name: string
  defaultCategoryId?: string | null
  aliases?: string[]
}

export interface UpdatePayeeRequest {
  name: string
  defaultCategoryId?: string | null
  isActive: boolean
}

// Plugins
export interface Plugin {
  id: string
  name: string
  version: string
  description: string
}

// SignalR
export interface FileImportNotification {
  batchId: string
  fileName: string
  accountId: string
  accountName: string
  totalTransactions: number
  newTransactions: number
  possibleDuplicates: number
}

export interface BankSyncNotification {
  connectionId: string
  institutionName: string
  transactionsImported: number
  transactionsSkipped: number
  status: string
}

export interface AiClassificationNotification {
  totalUncategorized: number
  classified: number
  skipped: number
  error?: string
}

export interface AppNotification {
  id: string
  type: 'FileImportReady' | 'BankSyncComplete' | 'AiClassificationComplete'
  data: FileImportNotification | BankSyncNotification | AiClassificationNotification
  timestamp: string
  read: boolean
}

// Bank Sync
export interface PlaidCredentials {
  isConfigured: boolean
  environment: string
}

export type SyncProvider = 'Plaid' | 'SimpleFIN'

export interface SyncConnection {
  id: string
  provider: SyncProvider
  institutionName: string
  institutionId: string | null
  isActive: boolean
  syncIntervalMinutes: number
  lastSyncAt: string | null
  lastSyncError: string | null
  createdAt: string
  linkedAccounts: LinkedAccountInfo[]
}

export interface LinkedAccountInfo {
  id: string
  externalAccountId: string
  externalAccountName: string
  externalAccountType: string | null
  externalAccountMask: string | null
  lastKnownBalance: number | null
  isEnabled: boolean
  accountId: string | null
  accountName: string | null
  lastSyncAt: string | null
}

export interface DiscoveredAccount {
  externalAccountId: string
  name: string
  type: string | null
  mask: string | null
  balance: number | null
  currency: string | null
}

export interface SyncResult {
  totalAccounts: number
  accountsSynced: number
  transactionsFetched: number
  transactionsImported: number
  transactionsSkipped: number
  accountResults: SyncAccountResult[]
}

export interface SyncAccountResult {
  externalAccountName: string
  purrseAccountName: string | null
  fetched: number
  imported: number
  skipped: number
  error: string | null
}

export interface SyncLogEntry {
  id: string
  connectionId: string
  institutionName: string
  linkedAccountId: string | null
  linkedAccountName: string | null
  status: 'Success' | 'PartialSuccess' | 'Failed' | 'Running'
  transactionsFetched: number
  transactionsImported: number
  transactionsSkipped: number
  errorMessage: string | null
  startedAt: string
  completedAt: string | null
  duration: string | null
}

export interface CreateLinkTokenResponse {
  linkToken: string
  expiration: string
}

// AI Categorization
export interface AiCategorizationSettings {
  isEnabled: boolean
  ollamaUrl: string
  modelName: string
  confidenceThreshold: number
  timeoutSeconds: number
  updatePayeeDefaults: boolean
  isChatEnabled: boolean
  systemPrompt: string | null
  userPromptTemplate: string | null
  chatContextSize: number
  chatBotName: string | null
}

export interface OllamaConnectionTestResult {
  success: boolean
  errorMessage: string | null
  availableModels: string[] | null
}

export interface ClassifyUncategorizedResult {
  totalUncategorized: number
  classified: number
  skipped: number
}

// AI Chat
export interface ChatConversation {
  id: string
  title: string | null
  createdAt: string
  updatedAt: string
}

export interface ChatMessage {
  id: string
  role: 'user' | 'assistant' | 'tool'
  content: string
  toolResultType: string | null
  toolResultJson: string | null
  createdAt: string
}

export interface ChatConversationDetail {
  id: string
  title: string | null
  messages: ChatMessage[]
  createdAt: string
  updatedAt: string
}

export interface SendChatMessageResponse {
  conversationId: string
  assistantMessage: ChatMessage
}

// Split form helper
export interface SplitFormItem {
  categoryId: string | null
  amount: number
  memo: string
}
