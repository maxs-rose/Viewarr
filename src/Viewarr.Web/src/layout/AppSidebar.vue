<script setup lang="ts">
import ThemeSwitcher from '@/layout/ThemeSwitcher.vue'
import { modules } from '@/modules'
</script>

<template>
  <aside
    class="flex w-16 shrink-0 flex-col items-center gap-2 border-r border-(--spectrum-gray-300) bg-(--spectrum-gray-100) py-3"
  >
    <img src="/icon-192.png" alt="Viewarr" class="mb-2 size-11 shrink-0" />
    <nav
      aria-label="Modules"
      class="flex min-h-0 w-full flex-1 flex-col items-center gap-2 overflow-y-auto"
    >
      <RouterLink
        v-for="module in modules"
        :key="module.name"
        v-slot="{ href, navigate, isActive }"
        :to="{ name: module.name }"
        custom
      >
        <a
          :href="href"
          :title="module.title"
          :aria-label="module.title"
          :aria-current="isActive ? 'page' : undefined"
          :style="{ '--module-color': module.color }"
          class="flex size-11 shrink-0 items-center justify-center rounded-xl outline-offset-2 outline-(--module-color) transition-colors focus-visible:outline-2"
          :class="
            isActive
              ? 'bg-(--module-color) text-white'
              : 'text-(--module-color) hover:bg-(--module-color)/15'
          "
          @click="navigate"
        >
          <component :is="module.icon" size="l" aria-hidden="true" />
        </a>
      </RouterLink>
    </nav>
    <ThemeSwitcher />
  </aside>
</template>
