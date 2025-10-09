<template>
  <div class="w-full bg-white rounded-lg shadow p-4">
    <h2 class="text-lg font-semibold text-gray-700 mb-4">{{ title }}</h2>
    <slot></slot>
  </div>
</template>

<script setup>
defineProps({
  title: {
    type: String,
    required: true
  }
});
</script>