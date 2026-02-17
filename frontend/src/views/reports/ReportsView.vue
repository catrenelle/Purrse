<template>
  <div>
    <h1 class="text-h4 mb-4">Reports</h1>

    <!-- Date Range Selector -->
    <v-card class="mb-4">
      <v-card-text>
        <v-row align="center">
          <v-col cols="auto">
            <v-btn-toggle v-model="preset" mandatory color="primary" density="compact">
              <v-btn value="thisMonth" size="small">This Month</v-btn>
              <v-btn value="lastMonth" size="small">Last Month</v-btn>
              <v-btn value="last3" size="small">Last 3 Months</v-btn>
              <v-btn value="last6" size="small">Last 6 Months</v-btn>
              <v-btn value="thisYear" size="small">This Year</v-btn>
              <v-btn value="lastYear" size="small">Last Year</v-btn>
              <v-btn value="custom" size="small">Custom</v-btn>
            </v-btn-toggle>
          </v-col>
          <v-col v-if="preset === 'custom'" cols="auto">
            <v-text-field
              v-model="customStart"
              type="date"
              label="Start Date"
              density="compact"
              hide-details
              style="max-width: 180px"
              class="d-inline-flex mr-2"
            />
          </v-col>
          <v-col v-if="preset === 'custom'" cols="auto">
            <v-text-field
              v-model="customEnd"
              type="date"
              label="End Date"
              density="compact"
              hide-details
              style="max-width: 180px"
            />
          </v-col>
          <v-spacer />
          <v-col cols="auto">
            <v-select
              v-model="selectedAccountIds"
              :items="accountsStore.accounts"
              item-title="name"
              item-value="id"
              label="Accounts"
              density="compact"
              hide-details
              clearable
              multiple
              chips
              style="min-width: 250px; max-width: 350px"
            />
          </v-col>
        </v-row>
      </v-card-text>
    </v-card>

    <!-- Tab Navigation -->
    <v-tabs v-model="activeTab" color="primary" class="mb-4">
      <v-tab value="spending"><v-icon start>mdi-chart-pie</v-icon>Spending by Category</v-tab>
      <v-tab value="income"><v-icon start>mdi-chart-bar</v-icon>Income vs Expense</v-tab>
      <v-tab value="networth"><v-icon start>mdi-chart-line</v-icon>Net Worth</v-tab>
      <v-tab value="cashflow"><v-icon start>mdi-chart-timeline-variant</v-icon>Cash Flow</v-tab>
    </v-tabs>

    <v-progress-linear v-if="loading" indeterminate color="primary" class="mb-4" />

    <!-- Spending by Category -->
    <v-window v-model="activeTab">
      <v-window-item value="spending">
        <v-card>
          <v-card-title>Spending by Category</v-card-title>
          <v-card-text v-if="spending">
            <v-row>
              <v-col cols="12" md="5">
                <div class="text-h5 mb-2">{{ formatCurrency(spending.totalSpending) }}</div>
                <p class="text-medium-emphasis mb-4">Total spending</p>
                <apexchart
                  v-if="spending.categories.length > 0"
                  ref="spendingChartRef"
                  type="donut"
                  height="300"
                  :options="spendingChartOptions"
                  :series="spendingChartSeries"
                />
                <div v-if="spending.categories.length > 0" class="d-flex flex-wrap justify-center ga-2 mt-2">
                  <div
                    v-for="(cat, idx) in spending.categories"
                    :key="cat.categoryName"
                    class="d-flex align-center ga-1 px-2 py-1 rounded cursor-pointer legend-item"
                    :class="{ 'spending-row-highlight': highlightedCategory === cat.categoryName }"
                    @mouseenter="highlightCategory(cat.categoryName)"
                    @mouseleave="unhighlightCategory()"
                  >
                    <span class="legend-dot" :style="{ backgroundColor: chartColors[idx % chartColors.length] }" />
                    <span class="text-caption">{{ cat.categoryName }}</span>
                  </div>
                </div>
                <div v-else class="text-center pa-8 text-medium-emphasis">No spending data for this period</div>
              </v-col>
              <v-col cols="12" md="7">
                <v-data-table
                  :headers="spendingHeaders"
                  :items="spending.categories"
                  density="compact"
                  :items-per-page="-1"
                  hide-default-footer
                  :sort-by="[{ key: 'amount', order: 'desc' }]"
                  :row-props="spendingRowProps"
                >
                  <template #item.amount="{ item }">{{ formatCurrency(item.amount) }}</template>
                  <template #item.percentage="{ item }">{{ item.percentage.toFixed(1) }}%</template>
                </v-data-table>
              </v-col>
            </v-row>
          </v-card-text>
          <v-card-text v-else-if="!loading" class="text-center pa-8 text-medium-emphasis">
            No spending data available for the selected period.
          </v-card-text>
        </v-card>
      </v-window-item>

      <!-- Income vs Expense -->
      <v-window-item value="income">
        <v-card>
          <v-card-title>Income vs Expense</v-card-title>
          <v-card-text v-if="incomeExpense && incomeExpense.months.length > 0">
            <apexchart
              type="bar"
              height="350"
              :options="incomeChartOptions"
              :series="incomeChartSeries"
            />
            <v-data-table
              :headers="incomeHeaders"
              :items="incomeTableItems"
              density="compact"
              :items-per-page="-1"
              hide-default-footer
              class="mt-4"
            >
              <template #item.income="{ item }">{{ formatCurrency(item.income) }}</template>
              <template #item.expenses="{ item }">{{ formatCurrency(item.expenses) }}</template>
              <template #item.net="{ item }">
                <span :class="item.net >= 0 ? 'text-success' : 'text-error'">
                  {{ formatCurrency(item.net) }}
                </span>
              </template>
            </v-data-table>
          </v-card-text>
          <v-card-text v-else-if="!loading" class="text-center pa-8 text-medium-emphasis">
            No income/expense data available for the selected period.
          </v-card-text>
        </v-card>
      </v-window-item>

      <!-- Net Worth -->
      <v-window-item value="networth">
        <v-card>
          <v-card-title>Net Worth Over Time</v-card-title>
          <v-card-text v-if="netWorth && netWorth.entries.length > 0">
            <apexchart
              type="area"
              height="350"
              :options="netWorthChartOptions"
              :series="netWorthChartSeries"
            />
            <v-data-table
              :headers="netWorthHeaders"
              :items="netWorthTableItems"
              density="compact"
              :items-per-page="-1"
              hide-default-footer
              class="mt-4"
            >
              <template #item.assets="{ item }">{{ formatCurrency(item.assets) }}</template>
              <template #item.liabilities="{ item }">{{ formatCurrency(item.liabilities) }}</template>
              <template #item.netWorth="{ item }">
                <span :class="item.netWorth >= 0 ? 'text-success' : 'text-error'">
                  {{ formatCurrency(item.netWorth) }}
                </span>
              </template>
            </v-data-table>
          </v-card-text>
          <v-card-text v-else-if="!loading" class="text-center pa-8 text-medium-emphasis">
            No net worth data available for the selected period.
          </v-card-text>
        </v-card>
      </v-window-item>

      <!-- Cash Flow -->
      <v-window-item value="cashflow">
        <v-card>
          <v-card-title>Cash Flow</v-card-title>
          <v-card-text v-if="cashFlow">
            <v-row class="mb-4">
              <v-col cols="12" sm="4">
                <v-card variant="tonal" color="success">
                  <v-card-text class="text-center">
                    <div class="text-caption">Total Inflow</div>
                    <div class="text-h6">{{ formatCurrency(cashFlow.totalInflow) }}</div>
                  </v-card-text>
                </v-card>
              </v-col>
              <v-col cols="12" sm="4">
                <v-card variant="tonal" color="error">
                  <v-card-text class="text-center">
                    <div class="text-caption">Total Outflow</div>
                    <div class="text-h6">{{ formatCurrency(cashFlow.totalOutflow) }}</div>
                  </v-card-text>
                </v-card>
              </v-col>
              <v-col cols="12" sm="4">
                <v-card variant="tonal" :color="cashFlow.netCashFlow >= 0 ? 'success' : 'error'">
                  <v-card-text class="text-center">
                    <div class="text-caption">Net Cash Flow</div>
                    <div class="text-h6">{{ formatCurrency(cashFlow.netCashFlow) }}</div>
                  </v-card-text>
                </v-card>
              </v-col>
            </v-row>
            <apexchart
              v-if="cashFlow.entries.length > 0"
              type="bar"
              height="350"
              :options="cashFlowChartOptions"
              :series="cashFlowChartSeries"
            />
            <v-data-table
              v-if="cashFlow.entries.length > 0"
              :headers="cashFlowHeaders"
              :items="cashFlowTableItems"
              density="compact"
              :items-per-page="-1"
              hide-default-footer
              class="mt-4"
            >
              <template #item.inflow="{ item }">{{ formatCurrency(item.inflow) }}</template>
              <template #item.outflow="{ item }">{{ formatCurrency(item.outflow) }}</template>
              <template #item.net="{ item }">
                <span :class="item.net >= 0 ? 'text-success' : 'text-error'">
                  {{ formatCurrency(item.net) }}
                </span>
              </template>
            </v-data-table>
          </v-card-text>
          <v-card-text v-else-if="!loading" class="text-center pa-8 text-medium-emphasis">
            No cash flow data available for the selected period.
          </v-card-text>
        </v-card>
      </v-window-item>
    </v-window>

    <v-snackbar v-model="snackbar" color="error" :timeout="3000">{{ snackbarText }}</v-snackbar>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useTheme } from 'vuetify'
import VueApexCharts from 'vue3-apexcharts'
import { reportsApi } from '@/services/reports'
import { useAccountsStore } from '@/stores/accounts'
import { formatCurrency, formatDate } from '@/utils/formatters'
import type {
  SpendingByCategoryReport,
  IncomeVsExpenseReport,
  NetWorthReport,
  CashFlowReport,
} from '@/types'

const apexchart = VueApexCharts

const theme = useTheme()
const isDark = computed(() => theme.global.current.value.dark)
const labelColor = computed(() => isDark.value ? '#E0E0E0' : '#333333')
const accountsStore = useAccountsStore()

const activeTab = ref('spending')
const preset = ref('thisMonth')
const customStart = ref('')
const customEnd = ref('')
const selectedAccountIds = ref<string[]>([])
const loading = ref(false)
const snackbar = ref(false)
const snackbarText = ref('')

const spendingChartRef = ref()
const highlightedCategory = ref<string | null>(null)

const spending = ref<SpendingByCategoryReport | null>(null)
const incomeExpense = ref<IncomeVsExpenseReport | null>(null)
const netWorth = ref<NetWorthReport | null>(null)
const cashFlow = ref<CashFlowReport | null>(null)


const dateRange = computed(() => {
  const now = new Date()
  let start: Date
  let end: Date = new Date(now.getFullYear(), now.getMonth(), now.getDate())

  switch (preset.value) {
    case 'thisMonth':
      start = new Date(now.getFullYear(), now.getMonth(), 1)
      break
    case 'lastMonth':
      start = new Date(now.getFullYear(), now.getMonth() - 1, 1)
      end = new Date(now.getFullYear(), now.getMonth(), 0)
      break
    case 'last3':
      start = new Date(now.getFullYear(), now.getMonth() - 3, 1)
      break
    case 'last6':
      start = new Date(now.getFullYear(), now.getMonth() - 6, 1)
      break
    case 'thisYear':
      start = new Date(now.getFullYear(), 0, 1)
      break
    case 'lastYear':
      start = new Date(now.getFullYear() - 1, 0, 1)
      end = new Date(now.getFullYear() - 1, 11, 31)
      break
    case 'custom':
      start = customStart.value ? new Date(customStart.value) : new Date(now.getFullYear(), now.getMonth() - 3, 1)
      end = customEnd.value ? new Date(customEnd.value) : now
      break
    default:
      start = new Date(now.getFullYear(), now.getMonth() - 3, 1)
  }

  return {
    startDate: start.toISOString().split('T')[0],
    endDate: end.toISOString().split('T')[0],
  }
})

// --- Spending by Category ---
const spendingHeaders = [
  { title: 'Category', key: 'categoryName' },
  { title: 'Amount', key: 'amount', align: 'end' as const },
  { title: 'Percentage', key: 'percentage', align: 'end' as const },
]

const spendingChartSeries = computed(() =>
  spending.value?.categories.map(c => c.amount) ?? []
)

let chartLeaveTimer: ReturnType<typeof setTimeout> | null = null

function setChartHighlight(categoryName: string | null) {
  if (chartLeaveTimer) { clearTimeout(chartLeaveTimer); chartLeaveTimer = null }
  if (categoryName) {
    highlightedCategory.value = categoryName
  } else {
    chartLeaveTimer = setTimeout(() => { highlightedCategory.value = null }, 100)
  }
}

const chartColors = ['#008FFB', '#00E396', '#FEB019', '#FF4560', '#775DD0', '#546E7A', '#26a69a', '#D10CE8', '#2E93fA', '#FF9800']

const spendingChartOptions = computed(() => ({
  chart: {
    type: 'donut' as const,
    events: {
      dataPointMouseEnter: (_e: any, _ctx: any, config: any) => {
        const labels = spending.value?.categories.map(c => c.categoryName) ?? []
        setChartHighlight(labels[config.dataPointIndex] ?? null)
      },
      dataPointMouseLeave: () => {
        setChartHighlight(null)
      },
    },
  },
  colors: chartColors,
  labels: spending.value?.categories.map(c => c.categoryName) ?? [],
  legend: { show: false },
  states: {
    active: { filter: { type: 'none' } },
    hover: { filter: { type: 'darken', value: 0.65 } },
  },
  plotOptions: { pie: { expandOnClick: false } },
  dataLabels: { style: { colors: ['#FFFFFF'] }, dropShadow: { enabled: true, top: 1, left: 1, blur: 2, opacity: 0.5 } },
  tooltip: {
    y: {
      formatter: (val: number) => formatCurrency(val),
    },
  },
}))

function highlightCategory(categoryName: string) {
  highlightedCategory.value = categoryName
  const chartEl = spendingChartRef.value?.$el as HTMLElement | undefined
  if (!chartEl) return
  const labels = spending.value?.categories.map(c => c.categoryName) ?? []
  const idx = labels.indexOf(categoryName)
  if (idx === -1) return
  // Reset all slices then highlight the target
  const paths = chartEl.querySelectorAll('.apexcharts-pie-area')
  paths.forEach((p, i) => {
    (p as HTMLElement).style.opacity = i === idx ? '1' : '0.35'
  })
}

function unhighlightCategory() {
  highlightedCategory.value = null
  const chartEl = spendingChartRef.value?.$el as HTMLElement | undefined
  if (!chartEl) return
  const paths = chartEl.querySelectorAll('.apexcharts-pie-area')
  paths.forEach(p => {
    (p as HTMLElement).style.opacity = '1'
  })
}

const spendingRowProps = ({ item }: any) => ({
  class: highlightedCategory.value === item.categoryName ? 'spending-row-highlight' : '',
  onMouseenter: () => highlightCategory(item.categoryName),
  onMouseleave: () => unhighlightCategory(),
})

// --- Income vs Expense ---
const incomeHeaders = [
  { title: 'Month', key: 'label' },
  { title: 'Income', key: 'income', align: 'end' as const },
  { title: 'Expenses', key: 'expenses', align: 'end' as const },
  { title: 'Net', key: 'net', align: 'end' as const },
]

const monthLabels = computed(() =>
  incomeExpense.value?.months.map(m => {
    const d = new Date(m.year, m.month - 1)
    return d.toLocaleDateString('en-US', { year: 'numeric', month: 'short' })
  }) ?? []
)

const incomeTableItems = computed(() =>
  incomeExpense.value?.months.map(m => ({
    label: new Date(m.year, m.month - 1).toLocaleDateString('en-US', { year: 'numeric', month: 'long' }),
    income: m.income,
    expenses: m.expenses,
    net: m.net,
  })) ?? []
)

const incomeChartSeries = computed(() => [
  { name: 'Income', data: incomeExpense.value?.months.map(m => m.income) ?? [] },
  { name: 'Expenses', data: incomeExpense.value?.months.map(m => m.expenses) ?? [] },
  { name: 'Net', type: 'line', data: incomeExpense.value?.months.map(m => m.net) ?? [] },
])

const incomeChartOptions = computed(() => ({
  chart: { type: 'bar' as const },
  plotOptions: { bar: { columnWidth: '60%' } },
  stroke: { width: [0, 0, 3] },
  xaxis: { categories: monthLabels.value, labels: { style: { colors: labelColor.value } } },
  yaxis: {
    labels: { formatter: (val: number) => formatCurrency(val), style: { colors: labelColor.value } },
  },
  colors: ['#4CAF50', '#F44336', '#2196F3'],
  legend: { position: 'top' as const, labels: { colors: labelColor.value } },
  tooltip: {
    y: { formatter: (val: number) => formatCurrency(val) },
  },
}))

// --- Net Worth ---
const netWorthHeaders = [
  { title: 'Date', key: 'date' },
  { title: 'Assets', key: 'assets', align: 'end' as const },
  { title: 'Liabilities', key: 'liabilities', align: 'end' as const },
  { title: 'Net Worth', key: 'netWorth', align: 'end' as const },
]

const netWorthTableItems = computed(() =>
  netWorth.value?.entries.map(e => ({
    date: formatDate(e.date),
    assets: e.assets,
    liabilities: e.liabilities,
    netWorth: e.netWorth,
  })) ?? []
)

const netWorthChartSeries = computed(() => [
  { name: 'Assets', data: netWorth.value?.entries.map(e => e.assets) ?? [] },
  { name: 'Liabilities', data: netWorth.value?.entries.map(e => e.liabilities) ?? [] },
  { name: 'Net Worth', data: netWorth.value?.entries.map(e => e.netWorth) ?? [] },
])

const netWorthChartOptions = computed(() => ({
  chart: { type: 'area' as const },
  xaxis: {
    categories: netWorth.value?.entries.map(e => formatDate(e.date)) ?? [],
    labels: { style: { colors: labelColor.value } },
  },
  yaxis: {
    labels: { formatter: (val: number) => formatCurrency(val), style: { colors: labelColor.value } },
  },
  colors: ['#4CAF50', '#F44336', '#2196F3'],
  stroke: { curve: 'smooth' as const, width: 2 },
  fill: { type: 'gradient', gradient: { opacityFrom: 0.3, opacityTo: 0.05 } },
  legend: { position: 'top' as const, labels: { colors: labelColor.value } },
  tooltip: {
    y: { formatter: (val: number) => formatCurrency(val) },
  },
}))

// --- Cash Flow ---
const cashFlowHeaders = [
  { title: 'Date', key: 'date' },
  { title: 'Inflow', key: 'inflow', align: 'end' as const },
  { title: 'Outflow', key: 'outflow', align: 'end' as const },
  { title: 'Net', key: 'net', align: 'end' as const },
]

const cashFlowTableItems = computed(() =>
  cashFlow.value?.entries.map(e => ({
    date: formatDate(e.date),
    inflow: e.inflow,
    outflow: e.outflow,
    net: e.net,
  })) ?? []
)

const cashFlowChartSeries = computed(() => [
  { name: 'Inflow', data: cashFlow.value?.entries.map(e => e.inflow) ?? [] },
  { name: 'Outflow', data: cashFlow.value?.entries.map(e => e.outflow) ?? [] },
])

const cashFlowChartOptions = computed(() => ({
  chart: { type: 'bar' as const },
  plotOptions: { bar: { columnWidth: '60%' } },
  xaxis: {
    categories: cashFlow.value?.entries.map(e => formatDate(e.date)) ?? [],
    labels: { style: { colors: labelColor.value } },
  },
  yaxis: {
    labels: { formatter: (val: number) => formatCurrency(val), style: { colors: labelColor.value } },
  },
  colors: ['#4CAF50', '#F44336'],
  legend: { position: 'top' as const, labels: { colors: labelColor.value } },
  tooltip: {
    y: { formatter: (val: number) => formatCurrency(val) },
  },
}))

// --- Data loading ---
async function fetchReport<T>(request: Promise<{ data: T }>): Promise<T | null> {
  try {
    const { data } = await request
    return data
  } catch (err: any) {
    const status = err?.response?.status
    if (status && status >= 500) {
      console.error('Report request failed:', err instanceof Error ? err.message : 'Unknown error')
      return null
    }
    // 4xx (including 404) treated as no data
    return null
  }
}

async function loadReports() {
  loading.value = true
  const { startDate, endDate } = dateRange.value

  const accts = selectedAccountIds.value.length ? selectedAccountIds.value : undefined
  const [s, ie, nw, cf] = await Promise.all([
    fetchReport(reportsApi.spendingByCategory(startDate, endDate, accts)),
    fetchReport(reportsApi.incomeVsExpense(startDate, endDate, accts)),
    fetchReport(reportsApi.netWorth(startDate, endDate, accts)),
    fetchReport(reportsApi.cashFlow(startDate, endDate, accts)),
  ])

  spending.value = s
  incomeExpense.value = ie
  netWorth.value = nw
  cashFlow.value = cf
  loading.value = false
}

function showError(text: string) {
  snackbarText.value = text
  snackbar.value = true
}

watch(dateRange, () => loadReports())
watch(selectedAccountIds, () => loadReports(), { deep: true })

onMounted(async () => {
  if (accountsStore.accounts.length === 0) {
    await accountsStore.fetchAccounts()
  }
  await loadReports()
})
</script>

<style scoped>
:deep(.spending-row-highlight) {
  background-color: rgba(var(--v-theme-primary), 0.15);
  transition: background-color 0.15s;
}
.legend-dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  flex-shrink: 0;
}
.legend-item {
  transition: background-color 0.15s;
}
</style>
