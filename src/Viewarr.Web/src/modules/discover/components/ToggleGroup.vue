<script setup lang="ts" generic="T extends string | number">
import type { Option } from '@/modules/discover/media'

type Props = {
  label: string
  options: Option<T>[]
}

const { label, options } = defineProps<Props>()
const selected = defineModel<T[]>({ required: true })

const toggle = (option: T) => {
  selected.value = selected.value.includes(option)
    ? selected.value.filter((value) => value !== option)
    : [...selected.value, option]
}
</script>

<template>
  <div role="group" :aria-label="label" class="flex flex-wrap gap-2">
    <sp-button
      v-for="{ value, label: text } in options"
      :key="value"
      size="s"
      :variant="selected.includes(value) ? 'primary' : 'secondary'"
      :treatment="selected.includes(value) ? 'fill' : 'outline'"
      :aria-pressed="selected.includes(value)"
      @click="toggle(value)"
    >
      {{ text }}
    </sp-button>
  </div>
</template>
