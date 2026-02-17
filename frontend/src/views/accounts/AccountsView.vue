<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h4">Accounts</h1>
      <v-spacer />
      <v-btn color="primary" prepend-icon="mdi-plus" @click="showDialog = true">Add Account</v-btn>
    </div>

    <template v-for="group in accountGroups" :key="group.label">
      <div v-if="group.accounts.length" class="mb-6">
        <div class="d-flex align-center mb-3">
          <h2 class="text-h6">{{ group.label }}</h2>
          <v-spacer />
          <span class="text-body-2 text-medium-emphasis">{{ formatCurrency(group.total) }}</span>
        </div>
        <v-row>
          <v-col v-for="account in group.accounts" :key="account.id" cols="12" md="6" lg="4">
            <v-card :to="`/accounts/${account.id}/transactions`" hover class="d-flex flex-column" height="100%">
              <v-card-title>
                <v-icon class="mr-2">{{ accountTypeIcon(account.type) }}</v-icon>
                {{ account.name }}
              </v-card-title>
              <v-card-subtitle>{{ account.institution }} - {{ accountTypeLabel(account.type) }}</v-card-subtitle>
              <v-card-text>
                <div class="text-h4" :class="account.balance >= 0 ? 'text-success' : 'text-error'">
                  {{ formatCurrency(account.balance) }}
                </div>
                <div v-if="account.creditLimit" class="text-caption mt-1">
                  Credit Limit: {{ formatCurrency(account.creditLimit) }}
                  ({{ ((Math.abs(account.balance) / account.creditLimit) * 100).toFixed(0) }}% used)
                </div>
                <div v-if="account.interestRate" class="text-caption">APR: {{ account.interestRate }}%</div>
              </v-card-text>
              <v-spacer />
              <v-card-actions>
                <v-btn size="small" variant="text" @click.prevent="editAccount(account)">Edit</v-btn>
                <v-btn v-if="account.hasLoanDetail" size="small" variant="text" color="info" :to="`/loans/${account.id}`" @click.stop>Loan Details</v-btn>
                <v-spacer />
                <v-btn size="small" variant="text" color="error" @click.prevent="confirmDelete(account)">Delete</v-btn>
              </v-card-actions>
            </v-card>
          </v-col>
        </v-row>
      </div>
    </template>

    <v-dialog v-model="showDialog" max-width="600">
      <v-card>
        <v-card-title>{{ editing ? 'Edit Account' : 'Add Account' }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.name" label="Account Name" required />
          <v-select v-model="form.type" label="Account Type" :items="accountTypes" item-title="label" item-value="value" />
          <v-text-field v-model="form.institution" label="Institution" />
          <v-text-field v-model="form.accountNumber" label="Account Number (last 4)" maxlength="4" />
          <v-text-field v-model.number="form.balance" label="Current Balance" type="number" prefix="$" />
          <v-text-field v-if="showCreditLimit" v-model.number="form.creditLimit" label="Credit Limit" type="number" prefix="$" />
          <v-text-field v-if="showInterestRate" v-model.number="form.interestRate" label="Interest Rate (APR)" type="number" suffix="%" />
          <v-textarea v-model="form.notes" label="Notes" rows="2" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showDialog = false">Cancel</v-btn>
          <v-btn color="primary" @click="saveAccount">{{ editing ? 'Update' : 'Create' }}</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="showDeleteDialog" max-width="400">
      <v-card>
        <v-card-title>Delete Account</v-card-title>
        <v-card-text>Are you sure you want to delete "{{ deleteTarget?.name }}"? This will also delete all transactions.</v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showDeleteDialog = false">Cancel</v-btn>
          <v-btn color="error" @click="doDelete">Delete</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useAccountsStore } from '@/stores/accounts'
import { formatCurrency, accountTypeLabel, accountTypeIcon } from '@/utils/formatters'
import type { Account } from '@/types'

const accountsStore = useAccountsStore()
const showDialog = ref(false)
const showDeleteDialog = ref(false)
const editing = ref(false)
const editingId = ref('')
const deleteTarget = ref<Account | null>(null)

const accountTypes = [
  { label: 'Checking', value: 'Checking' }, { label: 'Savings', value: 'Savings' },
  { label: 'Credit Card', value: 'CreditCard' }, { label: 'Auto Loan', value: 'AutoLoan' },
  { label: 'Personal Loan', value: 'PersonalLoan' }, { label: 'Mortgage', value: 'Mortgage' },
  { label: 'Line of Credit', value: 'LineOfCredit' }, { label: '401(k)', value: 'Retirement401k' },
  { label: 'IRA', value: 'IRA' }, { label: 'Brokerage', value: 'Brokerage' }, { label: 'Cash', value: 'Cash' },
]

const form = ref({ name: '', type: 'Checking', institution: '', accountNumber: '', balance: 0, creditLimit: null as number | null, interestRate: null as number | null, notes: '' })

const liabilityTypes = ['CreditCard', 'AutoLoan', 'PersonalLoan', 'Mortgage', 'LineOfCredit']

const accountGroups = computed(() => {
  const assets = accountsStore.accounts.filter(a => !liabilityTypes.includes(a.type))
  const liabilities = accountsStore.accounts.filter(a => liabilityTypes.includes(a.type))
  return [
    { label: 'Assets', accounts: assets, total: assets.reduce((sum, a) => sum + a.balance, 0) },
    { label: 'Liabilities', accounts: liabilities, total: liabilities.reduce((sum, a) => sum + a.balance, 0) },
  ]
})

const showCreditLimit = computed(() => ['CreditCard', 'LineOfCredit'].includes(form.value.type))
const showInterestRate = computed(() => liabilityTypes.includes(form.value.type))

onMounted(() => accountsStore.fetchAccounts())

function editAccount(account: Account) {
  editing.value = true
  editingId.value = account.id
  form.value = { name: account.name, type: account.type, institution: account.institution || '', accountNumber: account.accountNumber || '', balance: account.balance, creditLimit: account.creditLimit, interestRate: account.interestRate, notes: account.notes || '' }
  showDialog.value = true
}

function confirmDelete(account: Account) {
  deleteTarget.value = account
  showDeleteDialog.value = true
}

async function saveAccount() {
  if (editing.value) {
    await accountsStore.updateAccount(editingId.value, { ...form.value, isActive: true, sortOrder: 0 })
  } else {
    await accountsStore.createAccount(form.value)
  }
  showDialog.value = false
  editing.value = false
  form.value = { name: '', type: 'Checking', institution: '', accountNumber: '', balance: 0, creditLimit: null, interestRate: null, notes: '' }
}

async function doDelete() {
  if (deleteTarget.value) {
    await accountsStore.deleteAccount(deleteTarget.value.id)
    showDeleteDialog.value = false
  }
}
</script>
