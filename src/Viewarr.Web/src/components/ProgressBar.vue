<script setup lang="ts">
type Props = {
  progress?: number
  indeterminate?: boolean
  percentage?: boolean
  disabled?: boolean
  label?: string
}

const {
  progress = 0,
  indeterminate = false,
  percentage = true,
  disabled = false,
  label = 'Progress',
} = defineProps<Props>()
</script>

<template>
  <div class="flex items-center gap-2">
    <!--
      Spectrum slides the indeterminate fill by a fixed 192px, whatever the bar's width. The fill is
      70% of the track, so 100% / 0.7 of its own width moves it exactly to the end.
    -->
    <sp-progress-bar
      class="w-0 max-w-none flex-1 [--spectrum-progressbar-size-default:calc(100%/0.7)]"
      :class="{ '[--mod-progressbar-fill-color:var(--spectrum-gray-500)]': disabled }"
      :progress="progress"
      :indeterminate="indeterminate"
      :aria-label="label"
    />
    <span
      v-if="!indeterminate && percentage"
      aria-hidden="true"
      class="w-10 text-right tabular-nums"
      :class="{ 'text-(--spectrum-gray-600)': disabled }"
    >
      {{ Math.round(progress) }}%
    </span>
  </div>
</template>
