<template>
  <div class="p-6">
    <div class="mb-6">
      <h2 class="text-2xl font-semibold text-gray-900">Historial de Ventas</h2>
    </div>

    <!-- Filters -->
    <div class="card mb-6">
      <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">
            Rango de Fechas
          </label>
          <div class="grid grid-cols-2 gap-2">
            <input
              type="date"
              v-model="filters.startDate"
              class="input"
            />
            <input
              type="date"
              v-model="filters.endDate"
              class="input"
            />
          </div>
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">
            Cliente
          </label>
          <input
            type="text"
            v-model="filters.customerName"
            placeholder="Buscar por cliente"
            class="input"
          />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">
            Monto Mínimo
          </label>
          <input
            type="number"
            v-model.number="filters.minAmount"
            min="0"
            step="0.01"
            class="input"
          />
        </div>
        <div class="flex items-end">
          <button @click="applyFilters" class="btn btn-primary w-full">
            Aplicar Filtros
          </button>
        </div>
      </div>
    </div>

    <!-- Sales Summary -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-6">
      <div class="card bg-blue-50">
        <h3 class="text-sm font-medium text-blue-900 mb-2">
          Total de Ventas
        </h3>
        <p class="text-2xl font-bold text-blue-600">
          ${{ formatCurrency(summary.totalSales) }}
        </p>
      </div>
      <div class="card bg-green-50">
        <h3 class="text-sm font-medium text-green-900 mb-2">
          Promedio por Venta
        </h3>
        <p class="text-2xl font-bold text-green-600">
          ${{ formatCurrency(summary.averageSale) }}
        </p>
      </div>
      <div class="card bg-purple-50">
        <h3 class="text-sm font-medium text-purple-900 mb-2">
          Total de Transacciones
        </h3>
        <p class="text-2xl font-bold text-purple-600">
          {{ summary.totalTransactions }}
        </p>
      </div>
    </div>

    <!-- Sales History Table -->
    <div class="card">
      <div class="table-container">
        <table class="table">
          <thead>
            <tr>
              <th class="th">Fecha</th>
              <th class="th">Cliente</th>
              <th class="th">Productos</th>
              <th class="th">Subtotal</th>
              <th class="th">IVA</th>
              <th class="th">Total</th>
              <th class="th">Acciones</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-gray-200">
            <tr v-for="sale in sales" :key="sale.id">
              <td class="td">
                {{ formatDate(sale.saleDate) }}
              </td>
              <td class="td">{{ sale.customerName }}</td>
              <td class="td">{{ sale.items.length }} items</td>
              <td class="td">${{ sale.subtotal.toFixed(2) }}</td>
              <td class="td">${{ sale.tax.toFixed(2) }}</td>
              <td class="td font-medium">${{ sale.total.toFixed(2) }}</td>
              <td class="td">
                <button
                  @click="viewSaleDetails(sale)"
                  class="text-blue-600 hover:text-blue-900"
                >
                  <EyeIcon class="h-5 w-5" />
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Sale Details Modal -->
      <Modal
        :show="!!selectedSale"
        title="Detalles de Venta"
        @close="selectedSale = null"
      >
        <div v-if="selectedSale" class="space-y-4">
          <div class="grid grid-cols-2 gap-4">
            <div>
              <p class="text-sm text-gray-500">Fecha</p>
              <p class="text-sm font-medium">
                {{ formatDate(selectedSale.saleDate) }}
              </p>
            </div>
            <div>
              <p class="text-sm text-gray-500">Cliente</p>
              <p class="text-sm font-medium">
                {{ selectedSale.customerName }}
              </p>
            </div>
          </div>

          <div>
            <h4 class="text-sm font-medium text-gray-900 mb-2">
              Productos
            </h4>
            <div class="border rounded-lg divide-y">
              <div
                v-for="item in selectedSale.items"
                :key="item.id"
                class="p-3 flex justify-between items-center"
              >
                <div>
                  <p class="text-sm font-medium">
                    {{ item.product.name }}
                  </p>
                  <p class="text-sm text-gray-500">
                    Cantidad: {{ item.quantity }}
                  </p>
                </div>
                <p class="text-sm font-medium">
                  ${{ (item.quantity * item.product.price).toFixed(2) }}
                </p>
              </div>
            </div>
          </div>

          <div class="pt-4 border-t border-gray-200 space-y-2">
            <div class="flex justify-between">
              <span class="text-gray-600">Subtotal:</span>
              <span>${{ selectedSale.subtotal.toFixed(2) }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-600">IVA (19%):</span>
              <span>${{ selectedSale.tax.toFixed(2) }}</span>
            </div>
            <div class="flex justify-between text-lg font-semibold">
              <span>Total:</span>
              <span>${{ selectedSale.total.toFixed(2) }}</span>
            </div>
          </div>
        </div>
        <template #actions>
           <button
            type="button"
            @click="selectedSale = null"
            class="btn btn-secondary"
          >
            Cerrar
          </button>
        </template>
      </Modal>
    </div>
  </div>
</template>

<script setup>
import { ref, onActivated } from 'vue'
import { storeToRefs } from 'pinia'
import { useMainStore } from '../stores/main'
import { EyeIcon, XMarkIcon } from '@heroicons/vue/24/outline'
import Modal from '../components/Modal.vue'
import ErrorAlert from '../components/ErrorAlert.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import { reportsService } from '../services/api'

const store = useMainStore()
const { loading, error, sales } = storeToRefs(store)

const filters = ref({
  startDate: '',
  endDate: '',
  customerName: '',
  minAmount: null
})

const summary = ref({
  totalSales: 0,
  averageSale: 0,
  totalTransactions: 0
})

const selectedSale = ref(null)

// Formatters
const formatCurrency = (value) => {
  return new Intl.NumberFormat('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value || 0)
}

const formatDate = (dateString) => {
  const date = new Date(dateString);
  return date.toLocaleDateString('es-CO'); // Formato dd/mm/yyyy
}

// Actions
const applyFilters = async () => {
  await store.fetchSales(filters.value)
  const summaryResponse = await reportsService.getSalesSummary(filters.value)
  summary.value = summaryResponse.data
}

const viewSaleDetails = (sale) => {
  selectedSale.value = sale
}

const clearFilters = () => {
  filters.value = {
    startDate: '',
    endDate: '',
    customerName: '',
    minAmount: null
  }
  applyFilters()
}

// Lifecycle hooks
onActivated(async () => {
  store.isLoading = true;
  // Set default date range to last 30 days
  const end = new Date()
  const start = new Date()
  start.setDate(start.getDate() - 30)
  
  filters.value.startDate = start.toISOString().split('T')[0]
  filters.value.endDate = end.toISOString().split('T')[0]
  
  await applyFilters()
})
</script>