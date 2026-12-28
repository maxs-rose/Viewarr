<script setup lang="ts">
import { computed, useId } from 'vue'

type Props = {
  label: string
  options: string[]
}

const { label, options } = defineProps<Props>()
const selected = defineModel<string[]>({ required: true })
const id = useId()

const remaining = computed(() =>
  options
    .filter((option) => !selected.value.includes(option))
    .map((option) => ({ value: option, itemText: option })),
)

// Picking an option puts its text in the field: move it to the tags and empty the field.
const onChange = (event: Event) => {
  const combobox = event.currentTarget as HTMLElementTagNameMap['sp-combobox']
  const picked = remaining.value.find(({ itemText }) => itemText === combobox.value)
  if (!picked) return
  selected.value = [...selected.value, picked.value]
  combobox.value = ''
}

const remove = (option: string) => {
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
      @change="onChange"
    />
    <sp-tags v-if="selected.length" :aria-label="`Selected: ${label}`">
      <sp-tag v-for="option in selected" :key="option" deletable @delete.prevent="remove(option)">
        {{ option }}
      </sp-tag>
    </sp-tags>
  </div>
</template>
