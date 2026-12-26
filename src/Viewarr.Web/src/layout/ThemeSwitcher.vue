<script lang="ts" setup>
import {computed} from 'vue'

import {useThemeStore} from '@/stores/theme'

const theme = useThemeStore()

const options = {
  system: {icon: 'sp-icon-device-desktop', label: 'System'},
  light: {icon: 'sp-icon-light', label: 'Light'},
  dark: {icon: 'sp-icon-moon', label: 'Dark'},
} as const

const current = computed(() => options[theme.preference])
</script>

<template>
  <button
      :aria-label="current.label"
      :title="current.label"
      class="flex size-11 shrink-0 cursor-pointer items-center justify-center rounded-xl outline-offset-2 outline-(--spectrum-gray-800) transition-colors hover:bg-(--spectrum-gray-300) focus-visible:outline-2"
      type="button"
      @click="theme.cycle"
  >
    <component :is="current.icon" aria-hidden="true" size="l"/>
  </button>
</template>
