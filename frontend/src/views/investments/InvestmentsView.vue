<template>
  <div>
    <h1 class="text-h4 mb-4">Investments</h1>

    <!-- No investment accounts -->
    <v-card v-if="investmentAccounts.length === 0 && !accountsStore.loading" class="text-center pa-8">
      <v-icon size="64" color="grey-lighten-1" class="mb-4">mdi-finance</v-icon>
      <h3 class="text-h6 mb-2">No Investment Accounts</h3>
      <p class="text-medium-emphasis">Add a 401(k), IRA, or Brokerage account to track your investments.</p>
    </v-card>

    <template v-if="investmentAccounts.length > 0">
      <!-- Account Selector -->
      <v-card class="mb-4">
        <v-card-text>
          <v-select
            v-model="selectedAccountId"
            :items="investmentAccounts"
            item-title="label"
            item-value="id"
            label="Select Investment Account"
            density="compact"
            hide-details
            prepend-inner-icon="mdi-finance"
          />
        </v-card-text>
      </v-card>

      <v-progress-linear v-if="loading" indeterminate color="primary" class="mb-4" />

      <template v-if="performance && !loading">
        <!-- No holdings: show account balance + prompt -->
        <template v-if="performance.holdings.length === 0">
          <v-card class="text-center pa-8">
            <div class="text-h4 mb-2" :class="selectedAccountBalance >= 0 ? 'text-success' : 'text-error'">
              {{ formatCurrency(selectedAccountBalance) }}
            </div>
            <div class="text-caption text-medium-emphasis mb-6">Account Balance</div>
            <v-icon size="48" color="grey-lighten-1" class="mb-4">mdi-chart-pie</v-icon>
            <p class="text-medium-emphasis">No individual holdings tracked for this account.</p>
            <p class="text-medium-emphasis text-caption mb-4">Add holdings to see allocation, cost basis, and performance.</p>
            <v-btn color="primary" prepend-icon="mdi-plus" @click="openAddDialog">Add Holding</v-btn>
          </v-card>
        </template>

        <!-- Has holdings: show full portfolio view -->
        <template v-else>
          <!-- Portfolio Summary -->
          <v-row class="mb-4">
            <v-col cols="12" sm="6" md="3">
              <v-card variant="tonal">
                <v-card-text class="text-center">
                  <div class="text-caption">Market Value</div>
                  <div class="text-h6">{{ formatCurrency(performance.totalMarketValue) }}</div>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" sm="6" md="3">
              <v-card variant="tonal">
                <v-card-text class="text-center">
                  <div class="text-caption">Cost Basis</div>
                  <div class="text-h6">{{ formatCurrency(performance.totalCostBasis) }}</div>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" sm="6" md="3">
              <v-card variant="tonal" :color="performance.totalGainLoss >= 0 ? 'success' : 'error'">
                <v-card-text class="text-center">
                  <div class="text-caption">Total Gain/Loss</div>
                  <div class="text-h6">{{ formatCurrency(performance.totalGainLoss) }}</div>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" sm="6" md="3">
              <v-card variant="tonal" :color="performance.totalGainLossPercent >= 0 ? 'success' : 'error'">
                <v-card-text class="text-center">
                  <div class="text-caption">Return</div>
                  <div class="text-h6">{{ formatPercent(performance.totalGainLossPercent) }}</div>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>

          <!-- Allocation Chart + Holdings Table -->
          <v-row>
            <v-col cols="12" md="4">
              <v-card>
                <v-card-title>Allocation</v-card-title>
                <v-card-text>
                  <apexchart
                    type="donut"
                    height="300"
                    :options="allocationChartOptions"
                    :series="allocationChartSeries"
                  />
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="8">
              <v-card>
                <v-card-title class="d-flex align-center">
                  Holdings
                  <v-spacer />
                  <v-btn color="primary" size="small" prepend-icon="mdi-plus" @click="openAddDialog">Add Holding</v-btn>
                </v-card-title>
                <v-card-text>
                  <v-data-table
                    :headers="holdingsHeaders"
                    :items="performance.holdings"
                    density="compact"
                    :items-per-page="-1"
                    hide-default-footer
                  >
                    <template #item.shares="{ item }">{{ item.shares.toFixed(4) }}</template>
                    <template #item.costBasis="{ item }">{{ formatCurrency(item.costBasis) }}</template>
                    <template #item.currentPrice="{ item }">{{ formatCurrency(item.currentPrice) }}</template>
                    <template #item.marketValue="{ item }">{{ formatCurrency(item.marketValue) }}</template>
                    <template #item.gainLoss="{ item }">
                      <span :class="item.gainLoss >= 0 ? 'text-success' : 'text-error'">
                        {{ formatCurrency(item.gainLoss) }}
                      </span>
                    </template>
                    <template #item.gainLossPercent="{ item }">
                      <span :class="item.gainLossPercent >= 0 ? 'text-success' : 'text-error'">
                        {{ formatPercent(item.gainLossPercent) }}
                      </span>
                    </template>
                    <template #item.actions="{ item }">
                      <div class="d-flex align-center ga-1">
                        <v-btn icon size="x-small" variant="text" @click="openEditDialog(item)">
                          <v-icon size="small">mdi-pencil</v-icon>
                        </v-btn>
                        <v-btn icon size="x-small" variant="text" color="error" @click="confirmDelete(item)">
                          <v-icon size="small">mdi-delete</v-icon>
                        </v-btn>
                      </div>
                    </template>
                  </v-data-table>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
        </template>
      </template>

      <v-card v-if="!loading && !performance && selectedAccountId" class="text-center pa-8">
        <v-icon size="48" color="grey-lighten-1" class="mb-4">mdi-chart-line</v-icon>
        <p class="text-medium-emphasis">Select an account above to view your portfolio.</p>
      </v-card>
    </template>

    <!-- Add/Edit Holding Dialog -->
    <v-dialog v-model="showHoldingDialog" max-width="500" persistent>
      <v-card>
        <v-card-title>{{ editingHolding ? 'Edit Holding' : 'Add Holding' }}</v-card-title>
        <v-card-text>
          <v-text-field
            v-if="!editingHolding"
            v-model="holdingForm.symbol"
            label="Symbol"
            placeholder="e.g. AAPL"
            :rules="[v => !!v || 'Symbol is required']"
          />
          <v-text-field
            v-if="!editingHolding"
            v-model="holdingForm.securityName"
            label="Security Name"
            placeholder="e.g. Apple Inc."
            :rules="[v => !!v || 'Name is required']"
          />
          <v-text-field
            v-model.number="holdingForm.shares"
            label="Shares"
            type="number"
            :rules="[v => v > 0 || 'Shares must be greater than 0']"
          />
          <v-text-field
            v-model.number="holdingForm.costBasisPerShare"
            label="Cost Basis Per Share"
            type="number"
            prefix="$"
            :rules="[v => v >= 0 || 'Cost basis must be non-negative']"
          />
          <div v-if="holdingForm.shares > 0 && holdingForm.costBasisPerShare > 0" class="text-caption text-medium-emphasis mb-4">
            Total Cost Basis: {{ formatCurrency(holdingForm.shares * holdingForm.costBasisPerShare) }}
          </div>
          <v-text-field
            v-model.number="holdingForm.currentPrice"
            label="Current Price (optional)"
            type="number"
            prefix="$"
            hint="Leave empty to keep existing price"
            persistent-hint
          />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showHoldingDialog = false">Cancel</v-btn>
          <v-btn color="primary" :loading="saving" @click="saveHolding">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Delete Confirmation Dialog -->
    <v-dialog v-model="showDeleteDialog" max-width="400">
      <v-card>
        <v-card-title>Delete Holding</v-card-title>
        <v-card-text>
          Are you sure you want to delete the holding for "{{ deletingHolding?.symbol }}"? This cannot be undone.
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showDeleteDialog = false">Cancel</v-btn>
          <v-btn color="error" :loading="saving" @click="deleteHolding">Delete</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-snackbar v-model="snackbar" :color="snackbarColor" :timeout="3000">{{ snackbarText }}</v-snackbar>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import VueApexCharts from 'vue3-apexcharts'
import { investmentsApi } from '@/services/investments'
import { useAccountsStore } from '@/stores/accounts'
import { formatCurrency, formatPercent, accountTypeLabel, accountTypeIcon } from '@/utils/formatters'
import type { InvestmentPerformance, InvestmentHolding } from '@/types'

const apexchart = VueApexCharts

const accountsStore = useAccountsStore()

const selectedAccountId = ref<string | null>(null)
const performance = ref<InvestmentPerformance | null>(null)
const loading = ref(false)
const saving = ref(false)
const snackbar = ref(false)
const snackbarText = ref('')
const snackbarColor = ref('success')

// Dialog state
const showHoldingDialog = ref(false)
const showDeleteDialog = ref(false)
const editingHolding = ref<InvestmentHolding | null>(null)
const deletingHolding = ref<InvestmentHolding | null>(null)
const holdingForm = ref({
  symbol: '',
  securityName: '',
  shares: 0,
  costBasisPerShare: 0,
  currentPrice: null as number | null,
})

const investmentAccountTypes = ['Retirement401k', 'IRA', 'Brokerage']

const investmentAccounts = computed(() =>
  accountsStore.accounts
    .filter(a => investmentAccountTypes.includes(a.type))
    .map(a => ({
      id: a.id,
      label: `${a.name} (${accountTypeLabel(a.type)})`,
      name: a.name,
      type: a.type,
      balance: a.balance,
      icon: accountTypeIcon(a.type),
    }))
)

const selectedAccountBalance = computed(() => {
  const acct = investmentAccounts.value.find(a => a.id === selectedAccountId.value)
  return acct?.balance ?? 0
})

// --- Allocation Chart ---
const allocationChartSeries = computed(() =>
  performance.value?.holdings.map(h => h.marketValue) ?? []
)

const allocationChartOptions = computed(() => ({
  chart: { type: 'donut' as const },
  labels: performance.value?.holdings.map(h => `${h.symbol} - ${h.securityName}`) ?? [],
  legend: { position: 'bottom' as const },
  tooltip: {
    y: {
      formatter: (val: number) => formatCurrency(val),
    },
  },
}))

// --- Holdings Table ---
const holdingsHeaders = [
  { title: 'Symbol', key: 'symbol' },
  { title: 'Name', key: 'securityName' },
  { title: 'Shares', key: 'shares', align: 'end' as const },
  { title: 'Cost Basis', key: 'costBasis', align: 'end' as const },
  { title: 'Price', key: 'currentPrice', align: 'end' as const },
  { title: 'Market Value', key: 'marketValue', align: 'end' as const },
  { title: 'Gain/Loss', key: 'gainLoss', align: 'end' as const },
  { title: 'Return', key: 'gainLossPercent', align: 'end' as const },
  { title: 'Actions', key: 'actions', sortable: false, width: '100px' },
]

async function loadPerformance() {
  if (!selectedAccountId.value) {
    performance.value = null
    return
  }
  loading.value = true
  try {
    const { data } = await investmentsApi.getPerformance(selectedAccountId.value)
    performance.value = data
  } catch {
    showSnackbar('Failed to load investment performance', 'error')
    performance.value = null
  } finally {
    loading.value = false
  }
}

function openAddDialog() {
  editingHolding.value = null
  holdingForm.value = { symbol: '', securityName: '', shares: 0, costBasisPerShare: 0, currentPrice: null }
  showHoldingDialog.value = true
}

function openEditDialog(holding: InvestmentHolding) {
  editingHolding.value = holding
  const costBasisPerShare = holding.shares > 0 ? holding.costBasis / holding.shares : 0
  holdingForm.value = {
    symbol: holding.symbol,
    securityName: holding.securityName,
    shares: holding.shares,
    costBasisPerShare: Math.round(costBasisPerShare * 100) / 100,
    currentPrice: holding.currentPrice || null,
  }
  showHoldingDialog.value = true
}

async function saveHolding() {
  if (!selectedAccountId.value) return
  saving.value = true
  try {
    const totalCostBasis = holdingForm.value.shares * holdingForm.value.costBasisPerShare
    if (editingHolding.value) {
      await investmentsApi.updateHolding(selectedAccountId.value, editingHolding.value.id, {
        shares: holdingForm.value.shares,
        costBasis: totalCostBasis,
        currentPrice: holdingForm.value.currentPrice || undefined,
      })
      showSnackbar('Holding updated')
    } else {
      await investmentsApi.createHolding(selectedAccountId.value, {
        symbol: holdingForm.value.symbol,
        securityName: holdingForm.value.securityName,
        shares: holdingForm.value.shares,
        costBasis: totalCostBasis,
        currentPrice: holdingForm.value.currentPrice || undefined,
      })
      showSnackbar('Holding added')
    }
    showHoldingDialog.value = false
    await loadPerformance()
  } catch {
    showSnackbar('Failed to save holding', 'error')
  } finally {
    saving.value = false
  }
}

function confirmDelete(holding: InvestmentHolding) {
  deletingHolding.value = holding
  showDeleteDialog.value = true
}

async function deleteHolding() {
  if (!selectedAccountId.value || !deletingHolding.value) return
  saving.value = true
  try {
    await investmentsApi.deleteHolding(selectedAccountId.value, deletingHolding.value.id)
    showDeleteDialog.value = false
    showSnackbar('Holding deleted')
    await loadPerformance()
  } catch {
    showSnackbar('Failed to delete holding', 'error')
  } finally {
    saving.value = false
  }
}

function showSnackbar(text: string, color = 'success') {
  snackbarText.value = text
  snackbarColor.value = color
  snackbar.value = true
}

watch(selectedAccountId, () => loadPerformance())

onMounted(async () => {
  if (accountsStore.accounts.length === 0) {
    await accountsStore.fetchAccounts()
  }
  if (investmentAccounts.value.length > 0) {
    selectedAccountId.value = investmentAccounts.value[0].id
  }
})
</script>
