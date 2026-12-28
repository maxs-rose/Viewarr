<script setup lang="ts" generic="T extends string | number">
import type { Option } from '@/modules/discover/media'
import { computed, useId } from 'vue'

type Props = {
  label: string
  options: Option<T>[]
}

const { label, options } = defineProps<Props>()
const selected = defineModel<T[]>({ required: true })
const id = useId()

const remaining = computed(() =>
  options
    .filter(({ value }) => !selected.value.includes(value))
    .map(({ value, label }) => ({ value: String(value), itemText: label })),
)

const labelOf = (value: T) => options.find((option) => option.value === value)?.label ?? value

// Picking an option puts its text in the field: move it to the tags and empty the field.
const onChange = (event: Event) => {
  const combobox = event.currentTarget as HTMLElementTagNameMap['sp-combobox']
  const picked = options.find(
    (option) => option.label === combobox.value && !selected.value.includes(option.value),
  )
  if (!picked) return
  selected.value = [...selected.value, picked.value]
  combobox.value = ''
}

const remove = (option: T) => {
  selected.value = selected.value.filter((value) => value !== option)
}
</script>

<template>
  <div class="flex flex-col gap-1">
    <sp-field-label :for="id">{{ label }}</sp-field-label>
    <sp-combobox
      :id="id"
      :label="label"
      autocomplete="list"
      class="w-full"
      :options.prop="remaining"
      :disabled.prop="remaining.length === 0"
      @change="onChange"
    />
    <sp-tags v-if="selected.length" :aria-label="`Selected: ${label}`">
      <sp-tag v-for="option in selected" :key="option" deletable @delete.prevent="remove(option)">
        {{ labelOf(option) }}
      </sp-tag>
    </sp-tags>
  </div>
</template>
