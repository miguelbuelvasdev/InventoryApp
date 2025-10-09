<template>
  <div v-if="show" class="fixed top-4 right-4 z-50">
    <div 
      class="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative"
      role="alert"
    >
      <strong class="font-bold">Error! </strong>
      <span class="block sm:inline">{{ message }}</span>
      <button 
        @click="show = false"
        class="absolute top-0 right-0 px-4 py-3"
      >
        <XMarkIcon class="h-5 w-5 text-red-500" />
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { XMarkIcon } from '@heroicons/vue/24/outline'

const props = defineProps({
  message: {
    type: String,
    required: true
  },
  duration: {
    type: Number,
    default: 5000
  }
})

const show = ref(true)

watch(() => props.message, () => {
  show.value = true
  if (props.duration > 0) {
    setTimeout(() => {
      show.value = false
    }, props.duration)
  }
})
</script>