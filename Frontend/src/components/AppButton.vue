<template>
  <button
    :class="[
      'inline-flex items-center px-4 py-2 border rounded-md shadow-sm text-sm font-medium',
      variant === 'primary' ? 'border-transparent text-white bg-blue-600 hover:bg-blue-700' :
      variant === 'secondary' ? 'border-gray-300 text-gray-700 bg-white hover:bg-gray-50' :
      variant === 'danger' ? 'border-transparent text-white bg-red-600 hover:bg-red-700' :
      'border-gray-300 text-gray-700 bg-white hover:bg-gray-50',
      disabled ? 'opacity-50 cursor-not-allowed' : '',
      block ? 'w-full justify-center' : ''
    ]"
    :disabled="disabled || loading"
    @click="$emit('click', $event)"
  >
    <template v-if="loading">
      <svg class="animate-spin -ml-1 mr-2 h-4 w-4" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
      </svg>
      {{ loadingText }}
    </template>
    <template v-else>
      <slot></slot>
    </template>
  </button>
</template>

<script setup>
defineProps({
  variant: {
    type: String,
    default: 'primary',
    validator: (value) => ['primary', 'secondary', 'danger'].includes(value)
  },
  disabled: {
    type: Boolean,
    default: false
  },
  loading: {
    type: Boolean,
    default: false
  },
  loadingText: {
    type: String,
    default: 'Cargando...'
  },
  block: {
    type: Boolean,
    default: false
  }
});

defineEmits(['click']);
</script>