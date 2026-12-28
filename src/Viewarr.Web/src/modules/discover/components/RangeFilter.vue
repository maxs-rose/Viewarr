<script setup lang="ts">
type Props = {
  label: string
  caption: string
  min: number
  max: number
  step: number
}

const { label, caption, min, max, step } = defineProps<Props>()
const range = defineModel<[number, number]>({ required: true })

const onInput = (event: Event) => {
  const { values } = event.currentTarget as HTMLElementTagNameMap['sp-slider']
  const { low, high } = values as Record<string, number>
  if (low !== undefined && high !== undefined) range.value = [low, high]
}
</script>

<template>
  <div>
    <sp-slider
      variant="range"
      :label="label"
      :min="min"
      :max="max"
      :step="step"
      class="w-full"
      @input="onInput"
      @change="onInput"
    >
      <sp-slider-handle slot="handle" name="low" :label="`Minimum ${label}`" :value="range[0]" />
      <sp-slider-handle slot="handle" name="high" :label="`Maximum ${label}`" :value="range[1]" />
    </sp-slider>
    <p class="text-center text-sm text-(--spectrum-gray-600)">{{ caption }}</p>
  </div>
</template>
