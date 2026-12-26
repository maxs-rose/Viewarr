<script lang="ts" setup>
import { computed } from 'vue'

import { useThemeStore } from '@/stores/theme'

const theme = useThemeStore()

const options = {
  system: { icon: 'sp-icon-device-desktop', label: 'System' },
  light: { icon: 'sp-icon-light', label: 'Light' },
  dark: { icon: 'sp-icon-contrast', label: 'Dark' },
} as const

const current = computed(() => options[theme.preference])
</script>

<template>
  <overlay-trigger triggered-by="hover">
    <sp-button slot="trigger" variant="secondary" icon-only @click="theme.cycle">
      <component :is="current.icon" aria-hidden="true" size="l" slot="icon" />
    </sp-button>
    <sp-tooltip slot="hover-content" placement="right"> {{ current.label }} </sp-tooltip>
  </overlay-trigger>
</template>
