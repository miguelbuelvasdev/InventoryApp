<template>
  <nav class="bg-white shadow-md fixed w-full top-0 left-0 z-50">
    <div class="w-full px-4">
      <div class="flex h-16 items-center">
        <!-- Hamburger menu button -->
        <div class="flex items-center">
          <button
            @click="toggleSidebar"
            class="inline-flex items-center justify-center p-2 rounded-md text-gray-600 hover:text-gray-900 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-inset focus:ring-blue-500"
          >
            <span class="sr-only">Open main menu</span>
            <Bars3Icon v-if="!isSidebarOpen" class="block h-6 w-6" />
            <XMarkIcon v-else class="block h-6 w-6" />
          </button>
        </div>

        <!-- Logo -->
        <div class="flex-1 flex justify-center">
          <h1 class="text-xl font-bold text-gray-800">InventoryApp</h1>
        </div>
      </div>
    </div>
  </nav>

  <!-- Sidebar -->
  <div
    v-if="isSidebarOpen"
    class="fixed inset-0 flex z-50"
    @click="closeSidebar"
  >
    <!-- Overlay -->
    <div class="fixed inset-0 bg-gray-600 bg-opacity-75"></div>

    <!-- Sidebar panel -->
    <div
      class="relative flex flex-col w-80 min-h-screen bg-white pt-16"
      @click.stop
    >
      <div class="flex-1 overflow-y-auto">
        <nav class="mt-2 px-4 space-y-1">
          <router-link
            v-for="item in navigation"
            :key="item.name"
            :to="item.href"
            :class="[
              $route.path === item.href
                ? 'bg-gray-100 text-gray-900'
                : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900',
              'group flex items-center px-2 py-2 text-base font-medium rounded-md'
            ]"
          >
            <component
              :is="item.icon"
              :class="[
                $route.path === item.href
                  ? 'text-gray-500'
                  : 'text-gray-400 group-hover:text-gray-500',
                'mr-4 h-6 w-6'
              ]"
              aria-hidden="true"
            />
            {{ item.name }}
          </router-link>
        </nav>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRoute } from 'vue-router'
import {
  HomeIcon,
  CubeIcon,
  UserGroupIcon,
  ShoppingCartIcon,
  CurrencyDollarIcon,
  ClockIcon,
  Bars3Icon,
  XMarkIcon
} from '@heroicons/vue/24/outline'

const route = useRoute()
const isSidebarOpen = ref(false)

const navigation = [
  { name: 'Inicio', href: '/', icon: HomeIcon },
  { name: 'Inventario', href: '/inventory', icon: CubeIcon },
  { name: 'Proveedores', href: '/suppliers', icon: UserGroupIcon },
  { name: 'Compras', href: '/purchases', icon: ShoppingCartIcon },
  { name: 'Ventas', href: '/sales', icon: CurrencyDollarIcon },
  { name: 'Historial Compras', href: '/purchase-history', icon: ClockIcon },
  { name: 'Historial Ventas', href: '/sales-history', icon: ClockIcon }
]

const toggleSidebar = () => {
  isSidebarOpen.value = !isSidebarOpen.value
}

const closeSidebar = () => {
  isSidebarOpen.value = false
}
</script>