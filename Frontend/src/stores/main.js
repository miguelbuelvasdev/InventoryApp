import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { productService, supplierService, purchaseService, saleService, reportsService } from '../services/api'

export const useMainStore = defineStore('main', () => {
  // State
  const products = ref([])
  const suppliers = ref([])
  const purchases = ref([])
  const sales = ref([])
  const isLoading = ref(false)
  const error = ref(null)

  // Reports state
  const inventorySummary = ref(null)
  const topSellingProducts = ref([])
  const salesTrends = ref([])
  const supplierPerformance = ref([])
  const lowStockAnalysis = ref([])


  // Getters
  const totalProducts = computed(() => products.value.length)
  const totalSuppliers = computed(() => suppliers.value.length)
  const totalPurchases = computed(() => 
    purchases.value.reduce((sum, p) => sum + p.total, 0)
  )
  const totalSales = computed(() => 
    sales.value.reduce((sum, s) => sum + s.total, 0)
  )
  
  const lowStockProducts = computed(() => 
    products.value.filter(p => p.stock <= 5)
  )

  // Actions
  async function fetchProducts() {
    try {
      isLoading.value = true
      const response = await productService.getAll()
      products.value = response.data
    } catch (err) {
      error.value = 'Error al cargar los productos'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function fetchSuppliers() {
    try {
      isLoading.value = true
      const response = await supplierService.getAll()
      suppliers.value = response.data
    } catch (err) {
      error.value = 'Error al cargar los proveedores'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  function setError(message) {
    error.value = message
    setTimeout(() => { error.value = null }, 5000)
  }

  async function createProduct(product) {
    try {
      isLoading.value = true
      const response = await productService.create(product)
      products.value.push(response.data)
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al crear el producto'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function updateProduct(id, product) {
    try {
      isLoading.value = true
      const response = await productService.update(id, product)
      const index = products.value.findIndex(p => p.id === id)
      if (index !== -1) {
        products.value[index] = response.data
      }
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al actualizar el producto'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function deleteProduct(id) {
    try {
      isLoading.value = true
      await productService.delete(id)
      products.value = products.value.filter(p => p.id !== id)
      error.value = null
    } catch (err) {
      error.value = 'Error al eliminar el producto'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function createPurchase(purchase) {
    try {
      isLoading.value = true
      const response = await purchaseService.create(purchase)
      purchases.value.push(response.data)
      // Actualizar stock de productos
      error.value = null
      await fetchProducts()
      return response.data
    } catch (err) {
      error.value = 'Error al registrar la compra'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function createSale(sale) {
    try {
      isLoading.value = true
      const response = await saleService.create(sale)
      sales.value.push(response.data)
      // Actualizar stock de productos
      error.value = null
      await fetchProducts()
      return response.data
    } catch (err) {
      error.value = 'Error al registrar la venta'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function createSupplier(supplier) {
    try {
      isLoading.value = true
      const response = await supplierService.create(supplier)
      suppliers.value.push(response.data)
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al crear el proveedor'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function updateSupplier(id, supplier) {
    try {
      isLoading.value = true
      const response = await supplierService.update(id, supplier)
      const index = suppliers.value.findIndex(s => s.id === id)
      if (index !== -1) {
        suppliers.value[index] = response.data
      }
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al actualizar el proveedor'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function deleteSupplier(id) {
    try {
      isLoading.value = true
      await supplierService.delete(id)
      suppliers.value = suppliers.value.filter(s => s.id !== id)
      error.value = null
    } catch (err) {
      error.value = 'Error al eliminar el proveedor'
      console.error(err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  // --- Reports Actions ---

  async function fetchSales(filters) {
    try {
      isLoading.value = true
      const response = await saleService.getAll(filters)
      sales.value = response.data
      error.value = null
    } catch (err) {
      error.value = 'Error al cargar las ventas'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function fetchPurchases(filters) {
    try {
      isLoading.value = true
      const response = await purchaseService.getAll(filters)
      purchases.value = response.data
      error.value = null
    } catch (err) {
      error.value = 'Error al cargar las compras'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function fetchInventorySummary() {
    try {
      isLoading.value = true
      const response = await reportsService.getInventorySummary()
      inventorySummary.value = response.data
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al cargar el resumen de inventario'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function fetchTopSellingProducts(params) {
    try {
      isLoading.value = true
      const response = await reportsService.getTopSellingProducts(params)
      topSellingProducts.value = response.data
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al cargar los productos más vendidos'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function fetchSalesTrends(params) {
    try {
      isLoading.value = true
      const response = await reportsService.getSalesTrends(params)
      salesTrends.value = response.data
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al cargar las tendencias de ventas'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  async function getLowStockAnalysis() {
    try {
      isLoading.value = true
      const response = await reportsService.getLowStockAnalysis()
      lowStockAnalysis.value = response.data
      error.value = null
      return response.data
    } catch (err) {
      error.value = 'Error al cargar el análisis de bajo stock'
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  // Helper to fetch data for dashboard
  async function fetchDashboardData() {
    await Promise.all([fetchInventorySummary(), fetchTopSellingProducts({ top: 5 }), fetchSalesTrends({ startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString(), endDate: new Date().toISOString(), period: 'daily' }), getLowStockAnalysis()])
  }

  return {
    // State
    products,
    suppliers,
    purchases,
    sales,
    isLoading,
    error,
    
    // Getters
    totalProducts,
    totalSuppliers,
    totalPurchases,
    totalSales,
    lowStockProducts,
    inventorySummary,
    topSellingProducts,
    salesTrends,
    lowStockAnalysis,
    supplierPerformance,
    
    // Actions
    setError,
    fetchProducts,
    fetchSuppliers,
    createProduct,
    updateProduct,
    deleteProduct,
    createPurchase,
    createSale,
    createSupplier,
    updateSupplier,
    deleteSupplier,
    fetchSales,
    fetchPurchases,
    fetchDashboardData
  }
})