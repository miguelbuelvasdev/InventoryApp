<template>
  <div class="p-6">
    <div class="mb-6">
      <h2 class="text-2xl font-semibold text-gray-900">Historial de Compras</h2>
    </div>

    <!-- Filters -->
    <div class="card mb-6">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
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
            Proveedor
          </label>
          <select v-model="filters.supplierId" class="input">
            <option value="">Todos los proveedores</option>
            <option
              v-for="supplier in suppliers"
              :key="supplier.id"
              :value="supplier.id"
            >
              {{ supplier.name }}
            </option>
          </select>
        </div>
        <div class="flex items-end">
          <button @click="applyFilters" class="btn btn-primary w-full">
            Aplicar Filtros
          </button>
        </div>
      </div>
    </div>

    <!-- Purchase History Table -->
    <div class="card">
      <div class="table-container">
        <table class="table">
          <thead>
            <tr>
              <th class="th">Fecha</th>
              <th class="th">Proveedor</th>
              <th class="th">Productos</th>
              <th class="th">Total</th>
              <th class="th">Acciones</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-gray-200">
            <tr v-for="purchase in purchases" :key="purchase.id">
              <td class="td">
                {{ formatDate(purchase.purchaseDate) }}
              </td>
              <td class="td">{{ purchase.supplier.name }}</td>
              <td class="td">{{ purchase.items.length }} items</td>
              <td class="td">${{ purchase.total.toFixed(2) }}</td>
              <td class="td">
                <button
                  @click="viewPurchaseDetails(purchase)"
                  class="text-blue-600 hover:text-blue-900"
                >
                  <EyeIcon class="h-5 w-5" />
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Purchase Details Modal -->
      <Modal
        :show="!!selectedPurchase"
        title="Detalles de Compra"
        @close="selectedPurchase = null"
      >
        <div v-if="selectedPurchase" class="space-y-4">
          <div class="grid grid-cols-2 gap-4">
            <div>
              <p class="text-sm text-gray-500">Fecha</p>
              <p class="text-sm font-medium">
                {{ formatDate(selectedPurchase.purchaseDate) }}
              </p>
            </div>
            <div>
              <p class="text-sm text-gray-500">Proveedor</p>
              <p class="text-sm font-medium">
                {{ selectedPurchase.supplier.name }}
              </p>
            </div>
          </div>

          <div>
            <h4 class="text-sm font-medium text-gray-900 mb-2">
              Productos
            </h4>
            <div class="border rounded-lg divide-y">
              <div
                v-for="item in selectedPurchase.items"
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
                  ${{ (item.quantity * item.price).toFixed(2) }}
                </p>
              </div>
            </div>
          </div>

          <div class="pt-4 border-t border-gray-200">
            <div class="flex justify-between text-lg font-semibold">
              <span>Total:</span>
              <span>${{ selectedPurchase.total.toFixed(2) }}</span>
            </div>
          </div>
        </div>
        <template #actions>
          <button
            type="button"
            @click="selectedPurchase = null"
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

const store = useMainStore()
const { loading, error, purchases, suppliers } = storeToRefs(store)

const filters = ref({
  startDate: '',
  endDate: '',
  supplierId: ''
})

const selectedPurchase = ref(null)

// Formatters
const formatCurrency = (value) => {
  return new Intl.NumberFormat('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value)
}

const formatDate = (dateString) => {
  const date = new Date(dateString);
  return date.toLocaleDateString('es-CO'); // Formato dd/mm/yyyy
}

// Actions
const applyFilters = async () => {
  await store.fetchPurchases(filters.value)
}

const clearFilters = () => {
  filters.value = {
    startDate: '',
    endDate: '',
    supplierId: ''
  }
  applyFilters()
}

const viewPurchaseDetails = (purchase) => {
  selectedPurchase.value = purchase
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
  
  await Promise.all([
    store.fetchSuppliers(),
    store.fetchPurchases()
  ])
})
</script>