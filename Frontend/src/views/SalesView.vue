<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h2 class="text-2xl font-semibold text-gray-900">Registrar Venta</h2>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <!-- Sale Form -->
      <div class="card">
        <form @submit.prevent="saveSale" class="space-y-6">
          <!-- Customer Information -->
          <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium text-gray-700">
                Nombre del Cliente
              </label>
              <input
                v-model="saleForm.customerName"
                type="text"
                required
                class="input mt-1"
              />
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700">
                Teléfono
              </label>
              <input
                v-model="saleForm.customerPhone"
                type="tel"
                class="input mt-1"
              />
            </div>
          </div>

          <!-- Product Selection -->
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Producto
            </label>
            <div class="flex space-x-2">
              <select
                v-model="selectedProduct"
                class="input mt-1 flex-grow"
              >
                <option value="">Seleccionar producto</option>
                <option
                  v-for="product in availableProducts"
                  :key="product.id"
                  :value="product"
                >
                  {{ product.name }} (Stock: {{ product.stock }})
                </option>
              </select>
              <button
                type="button"
                @click="addProductToList"
                class="btn btn-secondary mt-1"
                :disabled="!selectedProduct || selectedProduct === ''"
              >
                <PlusIcon class="h-5 w-5" />
              </button>
            </div>
          </div>

          <!-- Products List -->
          <div v-if="saleForm.items.length > 0">
            <h4 class="text-sm font-medium text-gray-700 mb-2">
              Productos Seleccionados
            </h4>
            <div class="space-y-2">
              <div
                v-for="(item, index) in saleForm.items"
                :key="index"
                class="flex items-center space-x-2 bg-gray-50 p-2 rounded"
              >
                <span class="flex-grow">{{ item.product.name }}</span>
                <div class="flex items-center space-x-2">
                  <input
                    type="number"
                    v-model.number="item.quantity"
                    :max="item.product.stock"
                    min="1"
                    class="input w-20"
                  />
                  <span class="w-24 text-right">
                    ${{ (item.quantity * item.product.price).toFixed(2) }}
                  </span>
                  <button
                    type="button"
                    @click="removeProduct(index)"
                    class="text-red-600 hover:text-red-900"
                  >
                    <TrashIcon class="h-5 w-5" />
                  </button>
                </div>
              </div>
            </div>
          </div>

          <!-- Subtotal, Tax, and Total -->
          <div class="pt-4 border-t border-gray-200 space-y-2">
            <div class="flex justify-between">
              <span class="text-gray-600">Subtotal:</span>
              <span>${{ subtotal.toFixed(2) }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-600">IVA (19%):</span>
              <span>${{ tax.toFixed(2) }}</span>
            </div>
            <div class="flex justify-between text-lg font-semibold">
              <span>Total:</span>
              <span>${{ total.toFixed(2) }}</span>
            </div>
          </div>

          <div class="flex justify-end">
            <button type="submit" class="btn btn-primary">
              Registrar Venta
            </button>
          </div>
        </form>
      </div>

      <!-- Recent Sales -->
      <div class="card">
        <h3 class="text-lg font-medium text-gray-900 mb-4">
          Ventas Recientes
        </h3>
        <div v-if="recentSales.length" class="space-y-4">
          <div
            v-for="sale in recentSales"
            :key="sale.id"
            class="p-4 bg-gray-50 rounded-lg"
          >
            <div class="flex justify-between items-start">
              <div>
                <p class="font-medium">{{ sale.customerName }}</p>
                <p class="text-sm text-gray-500">
                  {{ new Date(sale.saleDate).toLocaleDateString() }}
                </p>
              </div>
              <p class="font-medium">${{ sale.total.toFixed(2) }}</p>
            </div>
            <div class="mt-2 text-sm text-gray-600">
              {{ sale.items.length }} productos
            </div>
          </div>
        </div>
        <div v-else class="text-center py-8 text-gray-500">
          No hay ventas recientes.
        </div>
      </div>
    </div>

    <!-- Confirmation Modal -->
    <Modal
      :show="showConfirmModal"
      title="Confirmar Venta"
      @close="showConfirmModal = false"
    >
      <p>¿Estás seguro de que deseas registrar esta venta?</p>
      <template #actions>
        <button @click="showConfirmModal = false" class="btn btn-secondary">
          Cancelar
        </button>
        <button @click="confirmSale" class="btn btn-primary">
          Confirmar
        </button>
      </template>
    </Modal>

    <!-- Success Modal -->
    <Modal
      :show="showSuccessModal"
      title="Venta Exitosa"
      @close="closeModals"
    >
      <div class="text-center">
        <div class="mx-auto flex items-center justify-center h-12 w-12 rounded-full bg-green-100">
          <svg class="h-6 w-6 text-green-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
          </svg>
        </div>
        <h3 class="mt-3 text-lg leading-6 font-medium text-gray-900">Venta registrada correctamente.</h3>
      </div>
       <template #actions>
        <button @click="closeModals" class="btn btn-primary w-full">
          Aceptar
        </button>
      </template>
    </Modal>

  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { storeToRefs } from 'pinia'
import { useMainStore } from '../stores/main'
import { PlusIcon, TrashIcon } from '@heroicons/vue/24/outline'
import Modal from '../components/Modal.vue'
import ErrorAlert from '../components/ErrorAlert.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'

const store = useMainStore()
const { products, sales, loading, error } = storeToRefs(store)

const selectedProduct = ref(null)
const saleForm = ref({
  customerName: '',
  customerPhone: '',
  items: []
})

const showConfirmModal = ref(false)
const showSuccessModal = ref(false)

const recentSales = computed(() => {
  return sales.value.slice().sort((a, b) => new Date(b.saleDate) - new Date(a.saleDate)).slice(0, 5)
})

// Computed properties
const availableProducts = computed(() => {
  return products.value.filter(p => p.stock > 0)
})

const subtotal = computed(() => {
  return saleForm.value.items.reduce(
    (sum, item) => sum + item.quantity * item.product.price,
    0
  )
})

const tax = computed(() => subtotal.value * 0.19)
const total = computed(() => subtotal.value + tax.value)

const addProductToList = () => {
  if (!selectedProduct.value) return

  saleForm.value.items.push({
    product: selectedProduct.value,
    quantity: 1
  })

  selectedProduct.value = null
}

const removeProduct = (index) => {
  saleForm.value.items.splice(index, 1)
}

const saveSale = async (e) => {
  e.preventDefault()
  if (saleForm.value.items.length === 0) {
    store.setError('Debe agregar al menos un producto a la venta')
    return
  }
  showConfirmModal.value = true
}

const confirmSale = async () => {
  try {
    const sale = {
      ...saleForm.value,
      customerName: saleForm.value.customerName,
      customerPhone: saleForm.value.customerPhone,
      items: saleForm.value.items.map(item => ({
        productId: item.product.id,
        quantity: item.quantity,
        price: item.product.price
      }))
    }

    await store.createSale(sale)
    showConfirmModal.value = false
    showSuccessModal.value = true
  } catch (error) {
    console.error('Error al procesar la venta:', error)
  }
}

const closeModals = () => {
  showConfirmModal.value = false
  showSuccessModal.value = false
  resetForm()
}

const resetForm = () => {
  saleForm.value = {
    customerName: '',
    customerPhone: '',
    items: []
  }
  selectedProduct.value = null
}

// Lifecycle hooks
  onActivated(async () => {
    store.isLoading = true;
    if (!products.value.length) {
      await store.fetchProducts()
    }
    await store.fetchSales()
  })
</script>