<script setup lang="ts">
import { VueQueryDevtools } from '@tanstack/vue-query-devtools'

import AppSidebar from '@/layout/AppSidebar.vue'
import { useThemeStore } from '@/stores/theme'

const theme = useThemeStore()
</script>

<template>
  <sp-theme
    system="spectrum"
    :color="theme.color"
    scale="medium"
    class="flex h-dvh bg-(--spectrum-gray-50) text-(--spectrum-gray-800)"
  >
    <AppSidebar />
    <main class="min-w-0 flex-1 overflow-y-auto p-6">
      <RouterView />
    </main>
  </sp-theme>
  <!-- Only included in development builds. -->
  <VueQueryDevtools :theme="theme.color" />
</template>
