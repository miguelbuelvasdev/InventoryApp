<template>
  <div class="container mx-auto px-4 py-8" v-if="!store.isLoading">
    <ErrorAlert 
      v-if="store.error"
      :message="store.error"
    />

    <div v-if="store.isLoading">
      <LoadingSpinner message="Cargando datos..." />
    </div>

    <template v-else>
      <!-- Resumen de inventario -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
        <DashboardCard title="Total Productos">
          <div class="flex items-center">
            <div class="p-3 rounded-full bg-blue-100">
              <CubeIcon class="h-6 w-6 text-blue-600" />
            </div>
            <div class="ml-4">
              <div class="text-2xl font-bold text-blue-600">
                {{ inventorySummary?.totalProducts ?? 0 }}
              </div>
            </div>
          </div>
        </DashboardCard>

        <DashboardCard title="Valor Total">
          <div class="flex items-center">
            <div class="p-3 rounded-full bg-green-100">
              <CurrencyDollarIcon class="h-6 w-6 text-green-600" />
            </div>
            <div class="ml-4">
              <div class="text-2xl font-bold text-green-600">
                ${{ formatCurrency(inventorySummary?.totalValue ?? 0) }}
              </div>
            </div>
          </div>
        </DashboardCard>

        <DashboardCard title="Productos Bajo Stock">
          <div class="flex items-center">
            <div class="p-3 rounded-full bg-yellow-100">
              <ExclamationTriangleIcon class="h-6 w-6 text-yellow-600" />
            </div>
            <div class="ml-4">
              <div class="text-2xl font-bold text-yellow-600">
                {{ inventorySummary?.lowStockProducts ?? 0 }}
              </div>
            </div>
          </div>
        </DashboardCard>

        <DashboardCard title="Productos Sin Stock">
          <div class="flex items-center">
            <div class="p-3 rounded-full bg-red-100">
              <XCircleIcon class="h-6 w-6 text-red-600" />
            </div>
            <div class="ml-4">
              <div class="text-2xl font-bold text-red-600">
                {{ inventorySummary?.outOfStockProducts ?? 0 }}
              </div>
            </div>
          </div>
        </DashboardCard>
      </div>

      <!-- Gráficos y reportes -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-8">
        <!-- Top productos vendidos -->
        <DashboardCard title="Top Productos Vendidos">
          <DataTable
            :columns="[
              { key: 'productName', label: 'Producto' },
              { key: 'totalQuantitySold', label: 'Cantidad' },
              { key: 'totalRevenue', label: 'Ingresos' }
            ]"
            :items="topSellingProducts.slice(0, 5)"
          >
            <template #totalRevenue="{ item }">
              ${{ formatCurrency(item.totalRevenue) }}
            </template>
          </DataTable>
        </DashboardCard>

        <!-- Tendencias de ventas -->
        <DashboardCard title="Tendencias de Ventas">
          <DataTable
            :columns="[
              { key: 'period', label: 'Período' },
              { key: 'totalSales', label: 'Ventas' },
              { key: 'totalAmount', label: 'Total' }
            ]"
            :items="salesTrends.slice(0, 5)"
          >
            <template #totalAmount="{ item }">
              ${{ formatCurrency(item.totalAmount) }}
            </template>
          </DataTable>
        </DashboardCard>
      </div>

      <!-- Lista de productos con bajo stock -->
      <DashboardCard title="Productos con Bajo Stock">
        <DataTable
          :columns="[
            { key: 'productName', label: 'Producto' },
            { key: 'currentStock', label: 'Stock Actual' },
            { key: 'minimumStock', label: 'Stock Mínimo' },
            { key: 'daysUntilStockout', label: 'Días hasta agotamiento' }
          ]"
          :items="lowStockAnalysis"
        >
          <template #currentStock="{ item }">
            <span :class="item.currentStock === 0 ? 'text-red-600 font-bold' : ''">
              {{ item.currentStock }}
            </span>
          </template>
          <template #daysUntilStockout="{ item }">
            <span :class="item.daysUntilStockout < 7 ? 'text-red-600 font-bold' : ''">
              {{ Math.round(item.daysUntilStockout) }}
            </span>
          </template>
        </DataTable>
      </DashboardCard>
    </template>
  </div>
</template>

<script setup>
import { onActivated } from 'vue';
import { storeToRefs } from 'pinia';
import { useMainStore } from '../stores/main';
import LoadingSpinner from '../components/LoadingSpinner.vue';
import ErrorAlert from '../components/ErrorAlert.vue';
import DashboardCard from '../components/DashboardCard.vue';
import DataTable from '../components/DataTable.vue';
import {
  CubeIcon,
  CurrencyDollarIcon,
  ExclamationTriangleIcon,
  XCircleIcon
} from '@heroicons/vue/24/outline';

const store = useMainStore();
const { isLoading, inventorySummary, topSellingProducts, salesTrends, lowStockAnalysis } = storeToRefs(store);

const formatCurrency = (value) => {
  return new Intl.NumberFormat('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value);
};

onActivated(async () => {
  store.isLoading = true;
  await store.fetchDashboardData();
});
</script>