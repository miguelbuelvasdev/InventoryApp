<template>
  <div class="p-6">
    <div class="flex justify-between items-center mb-6">
      <h2 class="text-2xl font-semibold text-gray-900">Registrar Compra</h2>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <!-- Purchase Form -->
      <div class="card">
        <form @submit.prevent="savePurchase" class="space-y-6">
          <!-- Supplier Selection -->
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Proveedor
            </label>
            <select
              v-model="purchaseForm.supplierId"
              required
              class="input mt-1"
            >
              <option value="">Seleccionar proveedor</option>
              <option
                v-for="supplier in suppliers"
                :key="supplier.id"
                :value="supplier.id"
              >
                {{ supplier.name }}
              </option>
            </select>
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
                  v-for="product in products"
                  :key="product.id"
                  :value="product"
                >
                  {{ product.name }}
                </option>
              </select>
              <button
                type="button"
                @click="addProductToList"
                class="btn btn-secondary mt-1"
                :disabled="!selectedProduct"
              >
                <PlusIcon class="h-5 w-5" />
              </button>
            </div>
          </div>

          <!-- Products List -->
          <div v-if="purchaseForm.items.length > 0">
            <h4 class="text-sm font-medium text-gray-700 mb-2">
              Productos Seleccionados
            </h4>
            <div class="space-y-2">
              <div
                v-for="(item, index) in purchaseForm.items"
                :key="index"
                class="flex items-center space-x-2 bg-gray-50 p-2 rounded"
              >
                <span class="flex-grow">{{ item.product.name }}</span>
                <div class="flex items-center space-x-2">
                  <input
                    type="number"
                    v-model.number="item.quantity"
                    min="1"
                    class="input w-20"
                  />
                  <input
                    type="number"
                    v-model.number="item.price"
                    min="0"
                    step="0.01"
                    class="input w-24"
                  />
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

          <!-- Total -->
          <div class="pt-4 border-t border-gray-200">
            <div class="flex justify-between text-lg font-semibold">
              <span>Total:</span>
              <span>${{ total.toFixed(2) }}</span>
            </div>
          </div>

          <div class="flex justify-end">
            <button type="submit" class="btn btn-primary">
              Registrar Compra
            </button>
          </div>
        </form>
      </div>

      <!-- Recent Purchases -->
      <div class="card">
        <h3 class="text-lg font-medium text-gray-900 mb-4">
          Compras Recientes
        </h3>
        <div v-if="recentPurchases.length" class="space-y-4">
          <div
            v-for="purchase in recentPurchases"
            :key="purchase.id"
            class="p-4 bg-gray-50 rounded-lg"
          >
            <div class="flex justify-between items-start">
              <div>
                <p class="font-medium">{{ purchase.supplier.name }}</p>
                <p class="text-sm text-gray-500">
                  {{ new Date(purchase.purchaseDate).toLocaleDateString() }}
                </p>
              </div>
              <p class="font-medium">${{ purchase.total.toFixed(2) }}</p>
            </div>
            <div class="mt-2 text-sm text-gray-600">
              {{ purchase.items.length }} productos
            </div>
          </div>
        </div>
        <div v-else class="text-center py-8 text-gray-500">
          No hay compras recientes.
        </div>
      </div>
    </div>

    <!-- Confirmation Modal -->
    <Modal
      :show="showConfirmModal"
      title="Confirmar Compra"
      @close="showConfirmModal = false"
    >
      <p>¿Estás seguro de que deseas registrar esta compra?</p>
      <template #actions>
        <button @click="showConfirmModal = false" class="btn btn-secondary">
          Cancelar
        </button>
        <button @click="confirmPurchase" class="btn btn-primary">
          Confirmar
        </button>
      </template>
    </Modal>

  </div>
</template>

<script setup>
import { ref, computed, onActivated } from 'vue'
import { storeToRefs } from 'pinia'
import { useMainStore } from '../stores/main'
import { PlusIcon, TrashIcon } from '@heroicons/vue/24/outline'
import Modal from '../components/Modal.vue'
import ErrorAlert from '../components/ErrorAlert.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'

const store = useMainStore()
const { loading, error, products, suppliers, purchases } = storeToRefs(store)

const selectedProduct = ref(null)
const showAddProductModal = ref(false)
const showConfirmModal = ref(false)

const purchaseForm = ref({
  supplierId: '',
  items: []
})

const newItem = ref({
  productId: '',
  quantity: 1,
  price: 0
})

// Computed properties
const selectedSupplier = computed(() => {
  return store.suppliers.find(s => s.id === purchaseForm.value.supplierId)
})

const total = computed(() => {
  return purchaseForm.value.items.reduce(
    (sum, item) => sum + item.quantity * item.price,
    0
  )
})

const recentPurchases = computed(() => {
  return purchases.value.slice().sort((a, b) => new Date(b.purchaseDate) - new Date(a.purchaseDate)).slice(0, 5)
})

const canSave = computed(() => {
  return purchaseForm.value.supplierId && 
         purchaseForm.value.items.length > 0 && 
         !store.loading
})

const addProductToList = () => {
  if (!selectedProduct.value) return

  purchaseForm.value.items.push({
    product: selectedProduct.value,
    quantity: 1,
    price: selectedProduct.value.price
  })

  selectedProduct.value = null
}

const removeProduct = (index) => {
  purchaseForm.value.items.splice(index, 1)
}

const formatCurrency = (value) => {
  return new Intl.NumberFormat('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value)
}

const savePurchase = async (e) => {
  e.preventDefault()
  if (!purchaseForm.value.items.length) {
    store.setError('Debe agregar al menos un producto a la compra')
    return
  }
  showConfirmModal.value = true
}

const confirmPurchase = async () => {
  try {
    const purchase = {
      supplierId: purchaseForm.value.supplierId,
      items: purchaseForm.value.items.map(item => ({
        productId: item.product.id,
        quantity: item.quantity,
        price: item.price
      }))
    }

    await store.createPurchase(purchase)
    showConfirmModal.value = false
    resetForm()
    await store.fetchPurchases()
  } catch (error) {
    console.error('Error al registrar la compra:', error)
  }
}

const resetForm = () => {
  purchaseForm.value = {
    supplierId: '',
    items: []
  }
  selectedProduct.value = null
  showAddProductModal.value = false
  showConfirmModal.value = false
}

// Lifecycle hooks
  onActivated(async () => {
    store.isLoading = true;
    await Promise.all([
      store.fetchSuppliers(),
      store.fetchProducts(),
      store.fetchPurchases()
    ])
  })
</script>