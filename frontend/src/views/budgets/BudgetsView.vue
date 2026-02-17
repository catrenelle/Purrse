<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h4">Budgets</h1>
    </div>

    <!-- Month Navigator -->
    <v-card class="mb-4">
      <v-card-text>
        <v-row align="center" justify="center">
          <v-col cols="auto">
            <v-btn icon variant="text" @click="prevMonth"><v-icon>mdi-chevron-left</v-icon></v-btn>
          </v-col>
          <v-col cols="auto">
            <h2 class="text-h5">{{ monthLabel }}</h2>
          </v-col>
          <v-col cols="auto">
            <v-btn icon variant="text" @click="nextMonth"><v-icon>mdi-chevron-right</v-icon></v-btn>
          </v-col>
        </v-row>
      </v-card-text>
    </v-card>

    <!-- Loading -->
    <v-progress-linear v-if="loading" indeterminate color="primary" class="mb-4" />

    <!-- No Budget State -->
    <v-card v-if="!loading && !budget" class="text-center pa-8">
      <v-icon size="64" color="grey-lighten-1" class="mb-4">mdi-calculator-variant</v-icon>
      <h3 class="text-h6 mb-2">No budget for {{ monthLabel }}</h3>
      <p class="text-medium-emphasis mb-4">Create a budget to track spending against your targets.</p>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreateDialog">Create Budget for {{ monthLabel }}</v-btn>
    </v-card>

    <!-- Budget Table -->
    <v-card v-if="!loading && budget">
      <v-card-title class="d-flex align-center">
        <span>Budget Items</span>
        <v-spacer />
        <v-btn size="small" variant="text" color="primary" prepend-icon="mdi-pencil" class="mr-2" @click="openEditDialog">Edit</v-btn>
        <v-btn size="small" variant="text" color="error" prepend-icon="mdi-delete" @click="confirmDelete">Delete</v-btn>
      </v-card-title>
      <v-data-table :headers="headers" :items="budgetItems" density="compact" :items-per-page="-1" hide-default-footer>
        <template #item.budgetedAmount="{ item }">
          {{ formatCurrency(item.budgetedAmount) }}
        </template>
        <template #item.actualAmount="{ item }">
          {{ formatCurrency(item.actualAmount) }}
        </template>
        <template #item.remaining="{ item }">
          <span :class="item.budgetedAmount - item.actualAmount >= 0 ? 'text-success' : 'text-error'">
            {{ formatCurrency(item.budgetedAmount - item.actualAmount) }}
          </span>
        </template>
        <template #item.progress="{ item }">
          <div class="d-flex align-center" style="min-width: 150px">
            <v-progress-linear
              :model-value="item.budgetedAmount > 0 ? (item.actualAmount / item.budgetedAmount) * 100 : 0"
              :color="getProgressColor(item.budgetedAmount > 0 ? (item.actualAmount / item.budgetedAmount) * 100 : 0)"
              height="8"
              rounded
              class="mr-2"
            />
            <span class="text-caption" style="min-width: 40px">
              {{ item.budgetedAmount > 0 ? Math.round((item.actualAmount / item.budgetedAmount) * 100) : 0 }}%
            </span>
          </div>
        </template>
        <template #body.append>
          <tr class="font-weight-bold bg-grey-lighten-4">
            <td>Total</td>
            <td>{{ formatCurrency(totalBudgeted) }}</td>
            <td>{{ formatCurrency(totalActual) }}</td>
            <td>
              <span :class="totalBudgeted - totalActual >= 0 ? 'text-success' : 'text-error'">
                {{ formatCurrency(totalBudgeted - totalActual) }}
              </span>
            </td>
            <td>
              <div class="d-flex align-center" style="min-width: 150px">
                <v-progress-linear
                  :model-value="totalBudgeted > 0 ? (totalActual / totalBudgeted) * 100 : 0"
                  :color="getProgressColor(totalBudgeted > 0 ? (totalActual / totalBudgeted) * 100 : 0)"
                  height="8"
                  rounded
                  class="mr-2"
                />
                <span class="text-caption" style="min-width: 40px">
                  {{ totalBudgeted > 0 ? Math.round((totalActual / totalBudgeted) * 100) : 0 }}%
                </span>
              </div>
            </td>
          </tr>
        </template>
      </v-data-table>
    </v-card>

    <!-- Create/Edit Budget Dialog -->
    <v-dialog v-model="showDialog" max-width="700" persistent>
      <v-card>
        <v-card-title>{{ editing ? 'Edit Budget' : 'Create Budget' }} - {{ monthLabel }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="dialogForm.notes" label="Notes (optional)" class="mb-4" />
          <div v-for="(item, index) in dialogForm.items" :key="index" class="d-flex align-center mb-2">
            <v-select
              v-model="item.categoryId"
              :items="expenseCategories"
              item-title="name"
              item-value="id"
              label="Category"
              density="compact"
              class="mr-2"
              style="flex: 2"
            />
            <v-text-field
              v-model.number="item.budgetedAmount"
              label="Amount"
              type="number"
              prefix="$"
              density="compact"
              style="flex: 1"
              class="mr-2"
            />
            <v-btn icon size="small" variant="text" color="error" @click="dialogForm.items.splice(index, 1)">
              <v-icon size="small">mdi-close</v-icon>
            </v-btn>
          </div>
          <v-btn variant="text" color="primary" prepend-icon="mdi-plus" size="small" @click="addDialogItem">Add Category</v-btn>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showDialog = false">Cancel</v-btn>
          <v-btn color="primary" :loading="saving" @click="saveBudget">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Delete Confirmation -->
    <v-dialog v-model="showDeleteDialog" max-width="400">
      <v-card>
        <v-card-title>Delete Budget</v-card-title>
        <v-card-text>Are you sure you want to delete the budget for {{ monthLabel }}? This cannot be undone.</v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="showDeleteDialog = false">Cancel</v-btn>
          <v-btn color="error" :loading="saving" @click="deleteBudget">Delete</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Snackbar -->
    <v-snackbar v-model="snackbar" :color="snackbarColor" :timeout="3000">{{ snackbarText }}</v-snackbar>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { budgetsApi } from '@/services/budgets'
import { categoriesApi } from '@/services/categories'
import { formatCurrency } from '@/utils/formatters'
import type { Budget, BudgetItem, Category } from '@/types'

const year = ref(new Date().getFullYear())
const month = ref(new Date().getMonth() + 1)
const budget = ref<Budget | null>(null)
const categories = ref<Category[]>([])
const loading = ref(false)
const saving = ref(false)
const showDialog = ref(false)
const showDeleteDialog = ref(false)
const editing = ref(false)
const snackbar = ref(false)
const snackbarText = ref('')
const snackbarColor = ref('success')

const monthLabel = computed(() =>
  new Date(year.value, month.value - 1).toLocaleDateString('en-US', { year: 'numeric', month: 'long' })
)

const expenseCategories = computed(() =>
  categories.value.filter(c => c.type === 'Expense' && c.isActive)
)

const budgetItems = computed(() => budget.value?.items || [])

const totalBudgeted = computed(() =>
  budgetItems.value.reduce((sum, item) => sum + item.budgetedAmount, 0)
)

const totalActual = computed(() =>
  budgetItems.value.reduce((sum, item) => sum + item.actualAmount, 0)
)

const headers = [
  { title: 'Category', key: 'categoryName' },
  { title: 'Budgeted', key: 'budgetedAmount', align: 'end' as const },
  { title: 'Actual', key: 'actualAmount', align: 'end' as const },
  { title: 'Remaining', key: 'remaining', align: 'end' as const },
  { title: '% Used', key: 'progress', width: '200px' },
]

const dialogForm = ref<{ notes: string; items: { categoryId: string; budgetedAmount: number }[] }>({
  notes: '',
  items: [],
})

function prevMonth() {
  if (month.value === 1) { month.value = 12; year.value-- }
  else month.value--
}

function nextMonth() {
  if (month.value === 12) { month.value = 1; year.value++ }
  else month.value++
}

function getProgressColor(percent: number): string {
  if (percent > 100) return 'error'
  if (percent >= 80) return 'warning'
  return 'success'
}

async function loadBudget() {
  loading.value = true
  budget.value = null
  try {
    const { data } = await budgetsApi.getByMonth(year.value, month.value)
    budget.value = data
  } catch (err: any) {
    if (err.response?.status === 404) {
      budget.value = null
    } else {
      showSnackbar('Failed to load budget', 'error')
    }
  } finally {
    loading.value = false
  }
}

async function loadCategories() {
  try {
    const { data } = await categoriesApi.getAll()
    categories.value = data
  } catch {
    showSnackbar('Failed to load categories', 'error')
  }
}

function openCreateDialog() {
  editing.value = false
  dialogForm.value = {
    notes: '',
    items: expenseCategories.value.map(c => ({ categoryId: c.id, budgetedAmount: 0 })),
  }
  showDialog.value = true
}

function openEditDialog() {
  if (!budget.value) return
  editing.value = true
  dialogForm.value = {
    notes: budget.value.notes || '',
    items: budget.value.items.map(item => ({
      categoryId: item.categoryId,
      budgetedAmount: item.budgetedAmount,
    })),
  }
  showDialog.value = true
}

function addDialogItem() {
  dialogForm.value.items.push({ categoryId: '', budgetedAmount: 0 })
}

async function saveBudget() {
  saving.value = true
  try {
    const items = dialogForm.value.items.filter(i => i.categoryId && i.budgetedAmount > 0)
    if (editing.value && budget.value) {
      await budgetsApi.update(budget.value.id, { notes: dialogForm.value.notes || undefined, items })
    } else {
      await budgetsApi.create({ year: year.value, month: month.value, notes: dialogForm.value.notes || undefined, items })
    }
    showDialog.value = false
    showSnackbar(editing.value ? 'Budget updated' : 'Budget created')
    await loadBudget()
  } catch {
    showSnackbar('Failed to save budget', 'error')
  } finally {
    saving.value = false
  }
}

function confirmDelete() {
  showDeleteDialog.value = true
}

async function deleteBudget() {
  if (!budget.value) return
  saving.value = true
  try {
    await budgetsApi.delete(budget.value.id)
    showDeleteDialog.value = false
    showSnackbar('Budget deleted')
    budget.value = null
  } catch {
    showSnackbar('Failed to delete budget', 'error')
  } finally {
    saving.value = false
  }
}

function showSnackbar(text: string, color = 'success') {
  snackbarText.value = text
  snackbarColor.value = color
  snackbar.value = true
}

watch([year, month], () => loadBudget())

onMounted(async () => {
  await loadCategories()
  await loadBudget()
})
</script>
