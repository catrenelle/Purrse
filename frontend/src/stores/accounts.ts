import { defineStore } from 'pinia'
import { ref } from 'vue'
import { accountsApi } from '@/services/accounts'
import type { Account } from '@/types'

export const useAccountsStore = defineStore('accounts', () => {
  const accounts = ref<Account[]>([])
  const loading = ref(false)

  async function fetchAccounts() {
    loading.value = true
    try {
      const { data } = await accountsApi.getAll()
      accounts.value = data
    } finally {
      loading.value = false
    }
  }

  async function createAccount(accountData: any) {
    const { data } = await accountsApi.create(accountData)
    accounts.value.push(data)
    return data
  }

  async function updateAccount(id: string, accountData: any) {
    const { data } = await accountsApi.update(id, accountData)
    const index = accounts.value.findIndex(a => a.id === id)
    if (index >= 0) accounts.value[index] = data
    return data
  }

  async function deleteAccount(id: string) {
    await accountsApi.delete(id)
    accounts.value = accounts.value.filter(a => a.id !== id)
  }

  return { accounts, loading, fetchAccounts, createAccount, updateAccount, deleteAccount }
})
