<script setup lang="ts">
type Props = {
  label: string
  options: string[]
}

const { label, options } = defineProps<Props>()
const selected = defineModel<string[]>({ required: true })

const toggle = (option: string) => {
  selected.value = selected.value.includes(option)
    ? selected.value.filter((value) => value !== option)
    : [...selected.value, option]
}
</script>

<template>
  <div role="group" :aria-label="label" class="flex flex-wrap gap-2">
    <sp-button
      v-for="option in options"
      :key="option"
      size="s"
      :variant="selected.includes(option) ? 'primary' : 'secondary'"
      :treatment="selected.includes(option) ? 'fill' : 'outline'"
      :aria-pressed="selected.includes(option)"
      @click="toggle(option)"
    >
      {{ option }}
    </sp-button>
  </div>
</template>
