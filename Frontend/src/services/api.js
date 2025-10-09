import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

// Products
export const productService = {
  getAll: () => api.get('/products'),
  getById: (id) => api.get(`/products/${id}`),
  create: (product) => api.post('/products', product),
  update: (id, product) => api.put(`/products/${id}`, product),
  delete: (id) => api.delete(`/products/${id}`),
  getLowStock: () => api.get('/products/low-stock')
};

// Suppliers
export const supplierService = {
  getAll: () => api.get('/suppliers'),
  getById: (id) => api.get(`/suppliers/${id}`),
  create: (supplier) => api.post('/suppliers', supplier),
  update: (id, supplier) => api.put(`/suppliers/${id}`, supplier),
  delete: (id) => api.delete(`/suppliers/${id}`)
};

// Purchases
export const purchaseService = {
  getAll: () => api.get('/purchases'),
  getById: (id) => api.get(`/purchases/${id}`),
  create: (purchase) => api.post('/purchases', purchase),
  delete: (id) => api.delete(`/purchases/${id}`),
  getHistory: (params) => api.get('/purchases/history', { params })
};

// Sales
export const saleService = {
  getAll: () => api.get('/sales'),
  getById: (id) => api.get(`/sales/${id}`),
  create: (sale) => api.post('/sales', sale),
  delete: (id) => api.delete(`/sales/${id}`),
  getHistory: (params) => api.get('/sales/history', { params }),
  getDailySummary: (date) => api.get('/sales/daily-summary', { params: { date } })
};

// Reports
export const reportsService = {
  getInventorySummary: () => api.get('/reports/inventory-summary'),
  getTopSellingProducts: (params) => api.get('/reports/top-selling-products', { params }),
  getTopPurchasedProducts: (params) => api.get('/reports/top-purchased-products', { params }),
  getSalesTrends: (params) => api.get('/reports/sales-trends', { params }),
  getSupplierPerformance: (params) => api.get('/reports/supplier-performance', { params }),
  getInventoryMovements: (productId, params) => api.get(`/reports/inventory-movements?productId=${productId}`, { params }),
  getLowStockAnalysis: () => api.get('/reports/low-stock-analysis')
};

export default {
  productService,
  supplierService,
  purchaseService,
  saleService,
  reportsService
};