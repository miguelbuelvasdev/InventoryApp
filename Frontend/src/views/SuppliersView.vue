<template>
  <div class="p-6">
    <ErrorAlert 
      v-if="store.error"
      :message="store.error"
    />
    
    <div class="flex justify-between items-center mb-6">
      <h2 class="text-2xl font-semibold text-gray-900">Proveedores</h2>
      <button
        @click="showNewSupplierModal = true"
        class="btn btn-primary flex items-center"
        :disabled="store.isLoading"
      >
        <PlusIcon class="h-5 w-5 mr-2" />
        Nuevo Proveedor
      </button>
    </div>

    <div v-if="store.isLoading" class="my-8">
      <LoadingSpinner message="Cargando proveedores..." />
    </div>

    <template v-else>
      <!-- Search -->
      <div class="mb-6">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Buscar proveedores..."
          class="input"
        />
      </div>

      <!-- Suppliers Table -->
      <div class="table-container">
        <table class="table">
          <thead>
            <tr>
              <th class="th">Nombre</th>
              <th class="th">Contacto</th>
              <th class="th">Dirección</th>
              <th class="th">Teléfono</th>
              <th class="th">Acciones</th>
            </tr>
          </thead>
          <tbody class="bg-white divide-y divide-gray-200">
            <tr v-if="filteredSuppliers.length === 0">
              <td colspan="5" class="td text-center text-gray-500">
                No hay proveedores registrados
              </td>
            </tr>
            <tr v-for="supplier in filteredSuppliers" :key="supplier.id">
              <td class="td">{{ supplier.name }}</td>
              <td class="td">{{ supplier.contact }}</td>
              <td class="td">{{ supplier.address }}</td>
              <td class="td">{{ supplier.phone }}</td>
              <td class="td">
                <div class="flex space-x-2">
                  <button
                    @click="editSupplier(supplier)"
                    class="text-blue-600 hover:text-blue-900"
                    :disabled="store.isLoading"
                  >
                    <PencilIcon class="h-5 w-5" />
                  </button>
                  <button
                    @click="confirmDelete(supplier)"
                    class="text-red-600 hover:text-red-900"
                    :disabled="store.isLoading"
                  >
                    <TrashIcon class="h-5 w-5" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </template>

    <!-- New/Edit Supplier Modal -->
    <Modal
      :show="showNewSupplierModal"
      :title="editingSupplier ? 'Editar Proveedor' : 'Nuevo Proveedor'"
      @close="closeModal"
    >
      <form @submit.prevent="saveSupplier">
        <div class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Nombre
            </label>
            <input
              v-model="supplierForm.name"
              type="text"
              required
              class="input mt-1"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Contacto
            </label>
            <input
              v-model="supplierForm.contact"
              type="text"
              required
              class="input mt-1"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Dirección
            </label>
            <textarea
              v-model="supplierForm.address"
              rows="2"
              required
              class="input mt-1"
            ></textarea>
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700">
              Teléfono
            </label>
            <input
              v-model="supplierForm.phone"
              type="tel"
              required
              class="input mt-1"
            />
          </div>
        </div>
        <div class="flex justify-end space-x-3 mt-6">
          <button
            type="button"
            @click="closeModal"
            class="btn btn-secondary"
            :disabled="store.isLoading"
          >
            Cancelar
          </button>
          <button type="submit" class="btn btn-primary" :disabled="store.isLoading">
            <LoadingSpinner v-if="store.isLoading" class="h-5 w-5 mr-2" />
            {{ editingSupplier ? 'Guardar' : 'Crear' }}
          </button>
        </div>
      </form>
    </Modal>
  </div>
</template>

<script setup>
import { ref, computed, onActivated } from 'vue'
import { useMainStore } from '../stores/main'
import {
  PlusIcon,
  PencilIcon,
  TrashIcon
} from '@heroicons/vue/24/outline'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import Modal from '../components/Modal.vue'
import ErrorAlert from '../components/ErrorAlert.vue'

const store = useMainStore()

onActivated(async () => {
  store.isLoading = true;
  await store.fetchSuppliers()
})

const searchQuery = ref('')
const showNewSupplierModal = ref(false)
const editingSupplier = ref(null)
const supplierToDelete = ref(null)
const supplierForm = ref({
  name: '',
  contact: '',
  address: '',
  phone: ''
})

const filteredSuppliers = computed(() => {
  if (!searchQuery.value) return store.suppliers
  
  const query = searchQuery.value.toLowerCase()
  return store.suppliers.filter(supplier =>
    supplier.name.toLowerCase().includes(query) ||
    supplier.contact.toLowerCase().includes(query) ||
    supplier.phone.includes(query)
  )
})

const editSupplier = (supplier) => {
  editingSupplier.value = supplier
  supplierForm.value = { ...supplier }
  showNewSupplierModal.value = true
}

const confirmDelete = (supplier) => {
  if (confirm(`¿Estás seguro de que deseas eliminar a ${supplier.name}?`)) {
    deleteSupplier(supplier.id)
  }
}

const deleteSupplier = async (id) => {
  try {
    await store.deleteSupplier(id)
  } catch (error) {
    console.error('Error al eliminar el proveedor:', error)
  }
}

const closeModal = () => {
  showNewSupplierModal.value = false
  editingSupplier.value = null
  supplierToDelete.value = null
  resetForm()
}

const saveSupplier = async () => {
  try {
    if (editingSupplier.value) {
      await store.updateSupplier(editingSupplier.value.id, supplierForm.value)
    } else {
      await store.createSupplier(supplierForm.value)
    }
    closeModal()
  } catch (error) {
    console.error('Error al guardar el proveedor:', error)
  }
}

const resetForm = () => {
  supplierForm.value = {
    name: '',
    contact: '',
    address: '',
    phone: ''
  }
}
</script>