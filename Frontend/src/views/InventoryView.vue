<template>
  <div class="container mx-auto px-4 py-8">
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-semibold text-gray-900">Inventario</h1>
      <div class="flex items-center space-x-4">
        <div class="flex items-center space-x-2">
          <input
            v-model="filters.search"
            type="text"
            placeholder="Buscar productos..."
            class="px-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          <select 
            v-model="filters.sortBy"
            class="px-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="name">Ordenar por Nombre</option>
            <option value="stock">Ordenar por Stock</option>
            <option value="price">Ordenar por Precio</option>
          </select>
        </div>
        <button
          @click="showNewProductModal = true"
          class="bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 flex items-center space-x-2"
        >
          <PlusIcon class="h-5 w-5" />
          <span>Nuevo Producto</span>
        </button>
      </div>
    </div>

    <ErrorAlert 
      v-if="store.error"
      :message="store.error"
      class="mb-4"
    />

    <div v-if="store.loading" class="flex justify-center py-12">
      <LoadingSpinner message="Cargando productos..." />
    </div>

    <div v-else-if="!filteredProducts.length" class="text-center py-12 text-gray-500">
      No se encontraron productos
    </div>

    <div v-else class="bg-white shadow-sm rounded-lg overflow-hidden">
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-gray-200">
          <thead class="bg-gray-50">
            <tr>
              <th v-for="header in tableHeaders" 
                  :key="header.key"
                  class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
              >
                {{ header.label }}
              </th>
              <th class="relative px-6 py-3">
                <span class="sr-only">Acciones</span>
              </th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-gray-200">
            <tr v-for="product in filteredProducts" :key="product.id">
              <td class="px-6 py-4 whitespace-nowrap">
                <div class="text-sm font-medium text-gray-900">{{ product.name }}</div>
                <div class="text-sm text-gray-500">SKU: {{ product.sku }}</div>
              </td>
              <td class="px-6 py-4">
                <div class="text-sm text-gray-900 whitespace-pre-line">{{ product.description }}</div>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-gray-100 text-gray-800">
                  {{ product.category }}
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap">
                <span
                  :class="[
                    'inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium',
                    getStockStatusClass(product)
                  ]"
                >
                  {{ product.stock }} unidades
                </span>
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900">
                ${{ formatCurrency(product.price) }}
              </td>
              <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                <div class="flex items-center space-x-3">
                  <button
                    @click="editProduct(product)"
                    class="text-blue-600 hover:text-blue-900"
                  >
                    <PencilIcon class="h-5 w-5" />
                  </button>
                  <button
                    @click="confirmDelete(product)"
                    class="text-red-600 hover:text-red-900"
                  >
                    <TrashIcon class="h-5 w-5" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Modal for Create/Edit Product -->
    <Modal
      :show="showNewProductModal"
      :title="editingProduct ? 'Editar Producto' : 'Nuevo Producto'"
      @close="closeModal"
    >
      <form @submit.prevent="saveProduct" class="space-y-6">
        <div class="grid grid-cols-1 gap-6">
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Nombre
            </label>
            <input
              v-model="productForm.name"
              type="text"
              required
              class="input mt-1"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-700">
              SKU
            </label>
            <input
              v-model="productForm.sku"
              type="text"
              class="input mt-1"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-700">
              Descripción
            </label>
            <textarea
              v-model="productForm.description"
              rows="3"
              class="input mt-1"
            ></textarea>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium text-gray-700">
                Categoría
              </label>
              <input
                v-model="productForm.category"
                type="text"
                class="input mt-1"
              />
            </div>

            <div>
              <label class="block text-sm font-medium text-gray-700">
                Precio
              </label>
              <div class="mt-1 relative rounded-md shadow-sm">
                <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                  <span class="text-gray-500 sm:text-sm">$</span>
                </div>
                <input
                  v-model.number="productForm.price"
                  type="number"
                  min="0"
                  step="0.01"
                  required
                  class="input pl-7"
                />
              </div>
            </div>

            <div>
              <label class="block text-sm font-medium text-gray-700">
                Stock
              </label>
              <input
                v-model.number="productForm.stock"
                type="number"
                min="0"
                required
                class="input mt-1"
              />
            </div>

            <div>
              <label class="block text-sm font-medium text-gray-700">
                Stock Mínimo
              </label>
              <input
                v-model.number="productForm.minimumStock"
                type="number"
                min="0"
                required
                class="input mt-1"
              />
            </div>
          </div>
        </div>

        <div class="mt-5 flex justify-end space-x-3">
          <button
            type="button"
            @click="closeModal"
            class="btn btn-secondary"
          >
            Cancelar
          </button>
          <button
            type="submit"
            :disabled="store.loading" class="btn btn-primary"
          >
            {{ editingProduct ? 'Guardar' : 'Crear' }}
          </button>
        </div>
      </form>
    </Modal>

    <!-- Delete Confirmation Modal -->
    <Modal
      :show="showDeleteModal"
      title="Confirmar Eliminación"
      @close="showDeleteModal = false"
    >
      <p class="text-sm text-gray-500">
        ¿Estás seguro que deseas eliminar el producto "{{ selectedProduct?.name }}"? Esta acción no se puede deshacer.
      </p>

      <div class="mt-5 flex justify-end space-x-3">
        <button
          type="button"
          @click="showDeleteModal = false"
          class="btn btn-secondary"
        >
          Cancelar
        </button>
        <button
          type="button"
          @click="deleteProduct"
          :disabled="store.loading" class="btn btn-danger"
        >
          Eliminar
        </button>
      </div>
    </Modal>
  </div>
</template>

<script setup>
import { ref, computed, onActivated } from 'vue'
import { storeToRefs } from 'pinia'
import { useMainStore } from '../stores/main'
import {
  PlusIcon,
  PencilIcon,
  TrashIcon
} from '@heroicons/vue/24/outline'
import Modal from '../components/Modal.vue'
import ErrorAlert from '../components/ErrorAlert.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'

const store = useMainStore()

// Reactive refs
const filters = ref({
  search: '',
  sortBy: 'name'
})

const showNewProductModal = ref(false)
const showDeleteModal = ref(false)
const editingProduct = ref(null)
const selectedProduct = ref(null)

const productForm = ref({
  name: '',
  description: '',
  category: '',
  sku: '',
  stock: 0,
  minimumStock: 0,
  price: 0
})

// Table configuration
const tableHeaders = [
  { key: 'name', label: 'Nombre' },
  { key: 'description', label: 'Descripción' },
  { key: 'category', label: 'Categoría' },
  { key: 'stock', label: 'Stock' },
  { key: 'price', label: 'Precio' }
]

// Computed properties
const filteredProducts = computed(() => {
  let result = [...store.products]
  
  if (filters.value.search) {
    const searchLower = filters.value.search.toLowerCase()
    result = result.filter(product =>
      (product.name && product.name.toLowerCase().includes(searchLower)) ||
      (product.description && product.description.toLowerCase().includes(searchLower)) ||
      (product.sku && product.sku.toLowerCase().includes(searchLower))
    )
  }
  
  result.sort((a, b) => {
    const key = filters.value.sortBy
    if (key === 'price' || key === 'stock') {
      return a[key] - b[key]
    }
    return a[key].localeCompare(b[key])
  })
  
  return result
})

// Methods
const formatCurrency = (value) => {
  return new Intl.NumberFormat('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value)
}

const getStockStatusClass = (product) => {
  if (product.stock === 0) {
    return 'bg-red-100 text-red-800'
  }
  if (product.stock <= product.minimumStock) {
    return 'bg-yellow-100 text-yellow-800'
  }
  return 'bg-green-100 text-green-800'
}

const resetForm = () => {
  productForm.value = {
    name: '',
    description: '',
    category: '',
    sku: '',
    stock: 0,
    minimumStock: 0,
    price: 0
  }
  editingProduct.value = null
  selectedProduct.value = null
}

const closeModal = () => {
  showNewProductModal.value = false
  showDeleteModal.value = false
  resetForm()
}

const editProduct = (product) => {
  editingProduct.value = product
  productForm.value = { ...product }
  showNewProductModal.value = true
}

const confirmDelete = (product) => {
  selectedProduct.value = product
  showDeleteModal.value = true
}

const saveProduct = async () => {
  try {
    if (editingProduct.value) {
      await store.updateProduct(editingProduct.value.id, productForm.value)
    } else {
      await store.createProduct(productForm.value)
    }
    closeModal()
  } catch (error) {
    console.error('Error al guardar el producto:', error)
  }
}

const deleteProduct = async () => {
  if (!selectedProduct.value) return
  
  try {
    await store.deleteProduct(selectedProduct.value.id)
    showDeleteModal.value = false
  } catch (error) {
    console.error('Error al eliminar el producto:', error)
  }
}

// Lifecycle hooks
onActivated(async () => {
  store.isLoading = true;
  await store.fetchProducts()
})
</script>