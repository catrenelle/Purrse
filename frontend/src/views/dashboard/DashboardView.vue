<template>
  <div>
    <h1 class="text-h4 mb-4">Dashboard</h1>
    <v-row v-if="loading">
      <v-col cols="12" class="text-center"><v-progress-circular indeterminate color="primary" size="64" /></v-col>
    </v-row>
    <template v-else-if="dashboard">
      <v-row>
        <v-col cols="12" md="4">
          <v-card color="primary" variant="tonal">
            <v-card-text>
              <div class="text-overline">Net Worth</div>
              <div class="text-h4">{{ formatCurrency(dashboard.netWorth) }}</div>
            </v-card-text>
          </v-card>
        </v-col>
        <v-col cols="12" md="4">
          <v-card color="success" variant="tonal">
            <v-card-text>
              <div class="text-overline">Total Assets</div>
              <div class="text-h4">{{ formatCurrency(dashboard.totalAssets) }}</div>
            </v-card-text>
          </v-card>
        </v-col>
        <v-col cols="12" md="4">
          <v-card color="error" variant="tonal">
            <v-card-text>
              <div class="text-overline">Total Liabilities</div>
              <div class="text-h4">{{ formatCurrency(dashboard.totalLiabilities) }}</div>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>

      <v-row class="mt-4">
        <v-col cols="12" md="6">
          <v-card>
            <v-card-title><v-icon class="mr-2">mdi-bank</v-icon>Accounts</v-card-title>
            <v-list density="compact">
              <v-list-item v-for="acct in dashboard.accounts" :key="acct.id" :to="`/accounts/${acct.id}/transactions`">
                <template #prepend><v-icon>{{ accountTypeIcon(acct.type) }}</v-icon></template>
                <v-list-item-title>{{ acct.name }}</v-list-item-title>
                <v-list-item-subtitle>{{ acct.institution }}</v-list-item-subtitle>
                <template #append>
                  <span :class="acct.balance >= 0 ? 'text-success' : 'text-error'">{{ formatCurrency(acct.balance) }}</span>
                </template>
              </v-list-item>
            </v-list>
          </v-card>
        </v-col>

        <v-col cols="12" md="6">
          <v-card>
            <v-card-title><v-icon class="mr-2">mdi-chart-pie</v-icon>Spending This Month (Top 10 Categories)</v-card-title>
            <v-card-text>
              <div class="text-h5 mb-2">{{ formatCurrency(dashboard.spendingSummary.thisMonth) }}</div>
              <div class="text-caption" :class="dashboard.spendingSummary.changePercent <= 0 ? 'text-success' : 'text-error'">
                {{ formatPercent(dashboard.spendingSummary.changePercent) }} vs last month
              </div>
              <v-list density="compact" class="mt-2">
                <v-list-item v-for="cat in dashboard.spendingSummary.topCategories" :key="cat.categoryName">
                  <v-list-item-title>{{ cat.categoryName }}</v-list-item-title>
                  <template #append>{{ formatCurrency(cat.amount) }}</template>
                </v-list-item>
              </v-list>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>

      <v-row class="mt-4">
        <v-col cols="12" md="6">
          <v-card>
            <v-card-title><v-icon class="mr-2">mdi-history</v-icon>Recent Transactions</v-card-title>
            <v-list density="compact">
              <v-list-item v-for="txn in dashboard.recentTransactions" :key="txn.id">
                <v-list-item-title>{{ txn.payeeName || 'Unknown' }}</v-list-item-title>
                <v-list-item-subtitle>{{ formatDate(txn.date) }} - {{ txn.accountName }}</v-list-item-subtitle>
                <template #append>
                  <span :class="txn.amount >= 0 ? 'text-success' : 'text-error'">{{ formatCurrency(txn.amount) }}</span>
                </template>
              </v-list-item>
            </v-list>
          </v-card>
        </v-col>

        <v-col cols="12" md="6">
          <v-card>
            <v-card-title><v-icon class="mr-2">mdi-calendar-clock</v-icon>Upcoming Transactions</v-card-title>
            <v-list density="compact">
              <v-list-item v-for="bill in dashboard.upcomingBills" :key="bill.id">
                <v-list-item-title>{{ bill.payeeName }}</v-list-item-title>
                <v-list-item-subtitle>Due {{ formatDate(bill.dueDate) }} - {{ bill.accountName }}</v-list-item-subtitle>
                <template #append>
                  <span class="text-error">{{ formatCurrency(bill.amount) }}</span>
                </template>
              </v-list-item>
              <v-list-item v-if="!dashboard.upcomingBills.length">
                <v-list-item-title class="text-center text-medium-emphasis">No upcoming transactions</v-list-item-title>
              </v-list-item>
            </v-list>
          </v-card>
        </v-col>
      </v-row>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import api from '@/services/api'
import type { DashboardData } from '@/types'
import { formatCurrency, formatDate, formatPercent, accountTypeIcon } from '@/utils/formatters'

const dashboard = ref<DashboardData | null>(null)
const loading = ref(true)

onMounted(async () => {
  try {
    const { data } = await api.get<DashboardData>('/dashboard')
    dashboard.value = data
  } finally {
    loading.value = false
  }
})
</script>
