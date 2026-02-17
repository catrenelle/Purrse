<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h4">Transactions</h1>
      <v-spacer />
      <v-btn
        v-if="aiEnabled"
        color="info"
        variant="tonal"
        prepend-icon="mdi-brain"
        :loading="classifying"
        class="mr-2"
        @click="classifyUncategorized"
      >
        Classify Uncategorized
      </v-btn>
      <v-btn color="secondary" prepend-icon="mdi-swap-horizontal" class="mr-2" @click="showTransferDialog = true">Transfer</v-btn>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openAddDialog">Add Transaction</v-btn>
    </div>

    <v-card class="mb-4">
      <v-card-text>
        <v-row>
          <v-col cols="12" md="3">
            <v-select
              v-model="accountFilter"
              label="Account"
              :items="accountOptions"
              item-title="name"
              item-value="id"
              density="compact"
              clearable
              @update:model-value="onAccountFilterChange"
            />
          </v-col>
          <v-col cols="12" md="3">
            <v-text-field v-model="search" label="Search" prepend-icon="mdi-magnify" clearable density="compact" @update:model-value="doSearch" />
          </v-col>
          <v-col cols="12" md="2">
            <v-text-field v-model="startDate" label="Start Date" type="date" density="compact" @update:model-value="doSearch" />
          </v-col>
          <v-col cols="12" md="2">
            <v-text-field v-model="endDate" label="End Date" type="date" density="compact" @update:model-value="doSearch" />
          </v-col>
          <v-col cols="12" md="2">
            <v-select v-model="statusFilter" label="Status" :items="['All','Uncleared','Cleared','Reconciled']" density="compact" @update:model-value="doSearch" />
          </v-col>
        </v-row>
      </v-card-text>
    </v-card>

    <v-card>
      <v-data-table-server
        :headers="headers"
        :items="transactions"
        :items-length="totalCount"
        :loading="loading"
        :items-per-page="itemsPerPage"
        :page="page"
        density="compact"
        show-expand
        :expand-on-click="false"
        @update:options="onTableOptions"
      >
        <template #item.date="{ item }">{{ formatDate(item.date) }}</template>
        <template #item.categoryName="{ item }">
          <span v-if="item.splits && item.splits.length > 1">({{ item.splits.length }} splits)</span>
          <span v-else>{{ item.categoryName }}</span>
        </template>
        <template #item.amount="{ item }">
          <span :class="item.amount >= 0 ? 'text-success' : 'text-error'">{{ formatCurrency(item.amount) }}</span>
        </template>
        <template #item.status="{ item }">
          <v-chip :color="item.status === 'Reconciled' ? 'success' : item.status === 'Cleared' ? 'info' : 'default'" size="x-small">{{ item.status }}</v-chip>
        </template>
        <template #item.data-table-expand="{ item, internalItem, toggleExpand, isExpanded }">
          <v-btn
            v-if="item.splits && item.splits.length > 1"
            icon
            size="x-small"
            variant="text"
            @click="toggleExpand(internalItem)"
          >
            <v-icon size="small">{{ isExpanded(internalItem) ? 'mdi-chevron-up' : 'mdi-chevron-down' }}</v-icon>
          </v-btn>
        </template>
        <template #expanded-row="{ columns, item }">
          <tr v-for="split in item.splits" :key="split.id" class="bg-grey-lighten-5">
            <td></td>
            <td></td>
            <td></td>
            <td>{{ split.categoryName || '—' }}</td>
            <td>{{ split.memo || '' }}</td>
            <td class="text-end">
              <span :class="split.amount >= 0 ? 'text-success' : 'text-error'">{{ formatCurrency(split.amount) }}</span>
            </td>
            <td :colspan="columns.length - 6"></td>
          </tr>
        </template>
        <template #item.actions="{ item }">
          <div class="d-flex">
            <v-btn icon size="x-small" variant="text" @click="editTransaction(item)"><v-icon size="small">mdi-pencil</v-icon></v-btn>
            <v-btn icon size="x-small" variant="text" color="error" @click="deleteTransaction(item.id)"><v-icon size="small">mdi-delete</v-icon></v-btn>
          </div>
        </template>
      </v-data-table-server>
    </v-card>

    <!-- Add/Edit Transaction Dialog -->
    <v-dialog v-model="showAddDialog" max-width="700">
      <v-card>
        <v-card-title>{{ editingTxn ? 'Edit Transaction' : 'Add Transaction' }}</v-card-title>
        <v-card-text>
          <v-select v-if="!accountFilter" v-model="txnForm.accountId" label="Account" :items="accountsStore.accounts" item-title="name" item-value="id" />
          <v-text-field v-model="txnForm.date" label="Date" type="date" />
          <v-text-field v-model.number="txnForm.amount" label="Amount" type="number" prefix="$" />
          <v-select v-model="txnForm.type" label="Type" :items="['Debit','Credit']" />
          <v-text-field v-model="txnForm.payeeName" label="Payee" />
          <v-select
            v-if="!useSplits"
            v-model="txnForm.categoryId"
            label="Category"
            :items="categories"
            item-title="name"
            item-value="id"
            clearable
          />
          <v-text-field v-model="txnForm.memo" label="Memo" />
          <v-text-field v-model="txnForm.checkNumber" label="Check #" />
          <v-select v-model="txnForm.status" label="Status" :items="['Uncleared','Cleared','Reconciled']" />

          <v-switch v-model="useSplits" label="Split across categories" color="primary" class="mt-2" />

          <div v-if="useSplits">
            <div class="d-flex align-center mb-2">
              <span class="text-subtitle-2">Split Items</span>
              <v-spacer />
              <span class="text-caption" :class="splitRemaining === 0 ? 'text-success' : 'text-error'">
                Remaining: {{ formatCurrency(splitRemaining) }}
              </span>
            </div>
            <div v-for="(split, index) in splits" :key="index" class="d-flex align-center mb-2">
              <v-select
                v-model="split.categoryId"
                label="Category"
                :items="categories"
                item-title="name"
                item-value="id"
                density="compact"
                clearable
                class="mr-2"
                style="flex: 2"
              />
              <v-text-field
                v-model.number="split.amount"
                label="Amount"
                type="number"
                prefix="$"
                density="compact"
                class="mr-2"
                style="flex: 1"
              />
              <v-text-field
                v-model="split.memo"
                label="Memo"
                density="compact"
                class="mr-2"
                style="flex: 1"
              />
              <v-btn icon size="small" variant="text" color="error" @click="splits.splice(index, 1)">
                <v-icon size="small">mdi-close</v-icon>
              </v-btn>
            </div>
            <v-btn variant="text" color="primary" prepend-icon="mdi-plus" size="small" @click="addSplit">Add Split</v-btn>
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showAddDialog = false">Cancel</v-btn>
          <v-btn color="primary" :disabled="useSplits && splitRemaining !== 0" @click="saveTxn">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Transfer Dialog -->
    <v-dialog v-model="showTransferDialog" max-width="500">
      <v-card>
        <v-card-title>Transfer Between Accounts</v-card-title>
        <v-card-text>
          <v-select v-model="transferForm.fromAccountId" label="From Account" :items="accountsStore.accounts" item-title="name" item-value="id" />
          <v-select v-model="transferForm.toAccountId" label="To Account" :items="accountsStore.accounts" item-title="name" item-value="id" />
          <v-text-field v-model="transferForm.date" label="Date" type="date" />
          <v-text-field v-model.number="transferForm.amount" label="Amount" type="number" prefix="$" />
          <v-text-field v-model="transferForm.memo" label="Memo" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showTransferDialog = false">Cancel</v-btn>
          <v-btn color="primary" @click="createTransfer">Transfer</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-snackbar v-model="classifySnackbar" :color="classifySnackbarColor" :timeout="5000">
      {{ classifySnackbarText }}
    </v-snackbar>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch, watchEffect } from 'vue'
import { useRouter } from 'vue-router'
import { transactionsApi } from '@/services/transactions'
import { categoriesApi } from '@/services/categories'
import { aiCategorizationApi } from '@/services/aiCategorization'
import { useAccountsStore } from '@/stores/accounts'
import { useNotifications } from '@/composables/useNotifications'
import { usePageContext } from '@/composables/usePageContext'
import { formatCurrency, formatDate } from '@/utils/formatters'
import type { Transaction, Category, SplitFormItem, AiClassificationNotification } from '@/types'

const props = defineProps<{ id?: string }>()
const router = useRouter()
const accountsStore = useAccountsStore()
const transactions = ref<Transaction[]>([])
const totalCount = ref(0)
const page = ref(1)
const itemsPerPage = ref(50)
const categories = ref<Category[]>([])
const loading = ref(false)
const accountFilter = ref<string | null>(props.id || null)
const search = ref('')
const startDate = ref('')
const endDate = ref('')
const statusFilter = ref('All')

const { setPageContext, clearPageContext, refreshTrigger } = usePageContext()

watch(refreshTrigger, () => {
  loadTransactions()
})

watchEffect(() => {
  const filters: string[] = []
  if (accountFilter.value) {
    const acct = accountsStore.accounts.find(a => a.id === accountFilter.value)
    filters.push(`account="${acct?.name || accountFilter.value}"`)
  }
  if (search.value) filters.push(`search="${search.value}"`)
  if (startDate.value) filters.push(`from ${startDate.value}`)
  if (endDate.value) filters.push(`to ${endDate.value}`)
  if (statusFilter.value !== 'All') filters.push(`status=${statusFilter.value}`)

  const filterDesc = filters.length > 0 ? ` (${filters.join(', ')})` : ''
  const lines = [`Transactions page${filterDesc} — showing ${transactions.value.length} of ${totalCount.value} transactions:`]

  for (const txn of transactions.value) {
    lines.push(`- ${txn.date.split('T')[0]} | ${txn.payeeName || '—'} | ${txn.categoryName || 'Uncategorized'} | ${txn.amount >= 0 ? '+' : ''}${txn.amount.toFixed(2)} | ${txn.status} | ID:${txn.id}`)
  }

  setPageContext(lines.join('\n'))
})

onUnmounted(() => clearPageContext())

const showAddDialog = ref(false)
const showTransferDialog = ref(false)
const editingTxn = ref(false)
const editingTxnId = ref('')
const useSplits = ref(false)
const splits = ref<SplitFormItem[]>([])
const aiEnabled = ref(false)
const classifying = ref(false)
const classifySnackbar = ref(false)
const classifySnackbarText = ref('')
const classifySnackbarColor = ref('success')

const headers = [
  { title: 'Date', key: 'date', width: '100px' },
  { title: 'Payee', key: 'payeeName' },
  { title: 'Category', key: 'categoryName' },
  { title: 'Memo', key: 'memo' },
  { title: 'Amount', key: 'amount', align: 'end' as const },
  { title: 'Status', key: 'status', width: '100px' },
  { title: '', key: 'actions', sortable: false, width: '80px' },
]

const txnForm = ref({
  accountId: '',
  date: new Date().toISOString().split('T')[0],
  amount: 0,
  type: 'Debit',
  payeeName: '',
  categoryId: null as string | null,
  memo: '',
  checkNumber: '',
  status: 'Uncleared'
})

const transferForm = ref({ fromAccountId: '', toAccountId: '', date: new Date().toISOString().split('T')[0], amount: 0, memo: '' })

const splitRemaining = computed(() => {
  const total = Math.abs(txnForm.value.amount)
  const splitTotal = splits.value.reduce((sum, s) => sum + Math.abs(s.amount || 0), 0)
  return Math.round((total - splitTotal) * 100) / 100
})

const accountOptions = computed(() => accountsStore.accounts)

function onAccountFilterChange(value: string | null) {
  if (value) {
    router.replace({ name: 'account-transactions', params: { id: value } })
  } else {
    router.replace({ name: 'transactions' })
  }
}

onMounted(async () => {
  await accountsStore.fetchAccounts()
  loadCategories()
  if (props.id) {
    txnForm.value.accountId = props.id
  }
  try {
    const { data } = await aiCategorizationApi.getSettings()
    aiEnabled.value = data.isEnabled && !!data.ollamaUrl?.trim() && !!data.modelName?.trim()
  } catch {}
})

watch(() => props.id, (newId) => {
  accountFilter.value = newId || null
  page.value = 1
  loadTransactions()
})

async function loadCategories() {
  try {
    const { data } = await categoriesApi.getAll()
    categories.value = data
  } catch {}
}

async function loadTransactions() {
  loading.value = true
  try {
    const acctId = accountFilter.value || undefined
    if (acctId && !search.value && !startDate.value && !endDate.value && statusFilter.value === 'All') {
      const { data } = await transactionsApi.getByAccount(acctId, page.value, itemsPerPage.value)
      transactions.value = data.items
      totalCount.value = data.totalCount
    } else {
      const { data } = await transactionsApi.search({
        accountId: acctId,
        searchText: search.value || undefined,
        startDate: startDate.value || undefined,
        endDate: endDate.value || undefined,
        status: statusFilter.value === 'All' ? undefined : statusFilter.value,
        page: page.value,
        pageSize: itemsPerPage.value,
      })
      transactions.value = data.items
      totalCount.value = data.totalCount
    }
  } finally {
    loading.value = false
  }
}

function doSearch() {
  page.value = 1
  loadTransactions()
}

let initialized = false
function onTableOptions(options: { page: number; itemsPerPage: number }) {
  if (initialized && options.page === page.value && options.itemsPerPage === itemsPerPage.value) return
  initialized = true
  page.value = options.page
  itemsPerPage.value = options.itemsPerPage
  loadTransactions()
}

function openAddDialog() {
  editingTxn.value = false
  editingTxnId.value = ''
  txnForm.value = {
    accountId: accountFilter.value || '',
    date: new Date().toISOString().split('T')[0],
    amount: 0,
    type: 'Debit',
    payeeName: '',
    categoryId: null,
    memo: '',
    checkNumber: '',
    status: 'Uncleared'
  }
  useSplits.value = false
  splits.value = []
  showAddDialog.value = true
}

function editTransaction(txn: Transaction) {
  editingTxn.value = true
  editingTxnId.value = txn.id
  txnForm.value = {
    accountId: txn.accountId,
    date: txn.date.split('T')[0],
    amount: Math.abs(txn.amount),
    type: txn.type,
    payeeName: txn.payeeName || '',
    categoryId: txn.categoryId,
    memo: txn.memo || '',
    checkNumber: txn.checkNumber || '',
    status: txn.status || 'Uncleared'
  }
  if (txn.splits && txn.splits.length > 1) {
    useSplits.value = true
    splits.value = txn.splits.map(s => ({
      categoryId: s.categoryId,
      amount: Math.abs(s.amount),
      memo: s.memo || ''
    }))
  } else {
    useSplits.value = false
    splits.value = []
  }
  showAddDialog.value = true
}

function addSplit() {
  splits.value.push({ categoryId: null, amount: 0, memo: '' })
}

async function saveTxn() {
  const amount = txnForm.value.type === 'Debit' ? -Math.abs(txnForm.value.amount) : Math.abs(txnForm.value.amount)
  const payload: any = {
    ...txnForm.value,
    amount,
    status: txnForm.value.status,
    splits: null
  }

  if (useSplits.value && splits.value.length > 0) {
    payload.categoryId = null
    payload.splits = splits.value
      .filter(s => s.categoryId && s.amount)
      .map(s => ({
        categoryId: s.categoryId,
        amount: txnForm.value.type === 'Debit' ? -Math.abs(s.amount) : Math.abs(s.amount),
        memo: s.memo || null
      }))
  }

  if (editingTxn.value) {
    await transactionsApi.update(editingTxnId.value, payload)
  } else {
    payload.accountId = txnForm.value.accountId || accountFilter.value
    await transactionsApi.create(payload)
  }
  showAddDialog.value = false
  editingTxn.value = false
  await loadTransactions()
}

async function deleteTransaction(id: string) {
  await transactionsApi.delete(id)
  await loadTransactions()
}

async function createTransfer() {
  await transactionsApi.createTransfer(transferForm.value)
  showTransferDialog.value = false
  await loadTransactions()
}

const { notifications } = useNotifications()

watch(notifications, (items) => {
  const latest = items.find(n => n.type === 'AiClassificationComplete' && !n.read)
  if (!latest || !classifying.value) return
  const data = latest.data as AiClassificationNotification
  if (data.error) {
    classifySnackbarColor.value = 'error'
    classifySnackbarText.value = data.error
  } else {
    classifySnackbarColor.value = 'success'
    classifySnackbarText.value = `Classified ${data.classified} of ${data.totalUncategorized} uncategorized transactions`
  }
  classifySnackbar.value = true
  classifying.value = false
  latest.read = true
  loadTransactions()
}, { deep: true })

async function classifyUncategorized() {
  classifying.value = true
  try {
    await aiCategorizationApi.classifyUncategorized({
      accountId: accountFilter.value || undefined,
      startDate: startDate.value || undefined,
      endDate: endDate.value || undefined,
      searchText: search.value || undefined,
      status: statusFilter.value === 'All' ? undefined : statusFilter.value,
    })
    classifySnackbarColor.value = 'info'
    classifySnackbarText.value = 'Classification started. You will be notified when it completes.'
    classifySnackbar.value = true
  } catch (e: any) {
    classifySnackbarColor.value = 'error'
    classifySnackbarText.value = e?.response?.data?.message || 'Failed to start classification'
    classifySnackbar.value = true
    classifying.value = false
  }
}
</script>
