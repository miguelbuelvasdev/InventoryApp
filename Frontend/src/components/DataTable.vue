<template>
  <div class="flex flex-col">
    <div class="-my-2 overflow-x-auto sm:-mx-6 lg:-mx-8">
      <div class="py-2 align-middle inline-block min-w-full sm:px-6 lg:px-8">
        <div class="shadow overflow-hidden border-b border-gray-200 sm:rounded-lg">
          <table class="min-w-full divide-y divide-gray-200">
            <thead class="bg-gray-50">
              <tr>
                <th
                  v-for="column in columns"
                  :key="column.key"
                  scope="col"
                  class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
                >
                  {{ column.label }}
                </th>
                <th v-if="hasActions" scope="col" class="relative px-6 py-3">
                  <span class="sr-only">Acciones</span>
                </th>
              </tr>
            </thead>
            <tbody class="bg-white divide-y divide-gray-200">
              <tr v-for="item in items" :key="getItemKey(item)">
                <td
                  v-for="column in columns"
                  :key="column.key"
                  class="px-6 py-4 whitespace-nowrap"
                >
                  <slot :name="column.key" :item="item">
                    {{ getValue(item, column.key) }}
                  </slot>
                </td>
                <td v-if="hasActions" class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <slot name="actions" :item="item"></slot>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  columns: {
    type: Array,
    required: true,
    validator: (value) => {
      return value.every((column) => 
        typeof column === 'object' && 
        'key' in column && 
        'label' in column
      );
    }
  },
  items: {
    type: Array,
    required: true
  },
  itemKey: {
    type: String,
    default: 'id'
  }
});

const hasActions = computed(() => {
  return !!useSlots().actions;
});

const getItemKey = (item) => {
  return item[props.itemKey];
};

const getValue = (item, key) => {
  return key.split('.').reduce((obj, k) => obj?.[k], item);
};
</script>