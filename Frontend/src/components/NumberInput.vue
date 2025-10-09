<template>
  <div class="relative">
    <div class="flex rounded-md shadow-sm ring-1 ring-inset ring-gray-300 focus-within:ring-2 focus-within:ring-inset focus-within:ring-blue-600">
      <input
        type="number"
        :value="modelValue"
        @input="$emit('update:modelValue', $event.target.valueAsNumber)"
        class="block flex-1 border-0 bg-transparent py-1.5 pl-3 text-gray-900 placeholder:text-gray-400 focus:ring-0 sm:text-sm sm:leading-6"
        :placeholder="placeholder"
        :min="min"
        :max="max"
        :step="step"
      />
      <div v-if="hasControls" class="absolute inset-y-0 right-0 flex items-center">
        <button
          type="button"
          class="px-2 h-full border-l border-gray-300 text-gray-500 hover:text-gray-700"
          @click="increment"
        >
          +
        </button>
        <button
          type="button"
          class="px-2 h-full border-l border-gray-300 text-gray-500 hover:text-gray-700"
          @click="decrement"
        >
          -
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  modelValue: {
    type: Number,
    required: true
  },
  min: {
    type: Number,
    default: null
  },
  max: {
    type: Number,
    default: null
  },
  step: {
    type: Number,
    default: 1
  },
  placeholder: {
    type: String,
    default: ''
  },
  hasControls: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['update:modelValue']);

const increment = () => {
  const newValue = props.modelValue + props.step;
  if (props.max === null || newValue <= props.max) {
    emit('update:modelValue', newValue);
  }
};

const decrement = () => {
  const newValue = props.modelValue - props.step;
  if (props.min === null || newValue >= props.min) {
    emit('update:modelValue', newValue);
  }
};
</script>