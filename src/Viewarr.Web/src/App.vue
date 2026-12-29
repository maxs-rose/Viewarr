<script setup lang="ts">
import { VueQueryDevtools } from '@tanstack/vue-query-devtools'

import AppSidebar from '@/layout/AppSidebar.vue'
import { useThemeStore } from '@/stores/theme'

const theme = useThemeStore()
</script>

<template>
  <sp-theme
    system="spectrum-two"
    :color="theme.color"
    scale="medium"
    class="flex h-dvh bg-(--spectrum-gray-25) text-(--spectrum-gray-800)"
  >
    <AppSidebar />
    <div class="flex min-w-0 flex-1 flex-col">
      <RouterView />
    </div>
  </sp-theme>
  <VueQueryDevtools :theme="theme.color" buttonPosition="bottom-left" />
</template>
