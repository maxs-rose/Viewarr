<script setup lang="ts">
import ThemeSwitcher from '@/layout/ThemeSwitcher.vue'
import { modules, type AppModule } from '@/modules'
import { useThemeStore } from '@/stores/theme'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()
const theme = useThemeStore()

const nav = async (path: string) => {
  await router.push(path)
}

// Subroutes count too: `matched` holds the current route and all of its parents.
const isActive = (name: string) => route.matched.some((record) => record.name === name)

// The current module gets a solid button in its colour, the others a coloured icon.
const buttonColors = ({ name, color }: AppModule) => {
  if (!isActive(name)) {
    const icon = `var(--spectrum-${color}-visual-color)`
    return {
      '--mod-button-content-color-default': icon,
      '--mod-button-content-color-hover': icon,
      '--mod-button-content-color-down': icon,
      '--mod-button-content-color-focus': icon,
    }
  }

  const background = `var(--spectrum-${color}-background-color-default)`
  const pressed = `color-mix(in srgb, ${background}, black 15%)`
  return {
    '--mod-button-background-color-default': background,
    '--mod-button-background-color-hover': pressed,
    '--mod-button-background-color-down': pressed,
    '--mod-button-background-color-focus': pressed,
  }
}
</script>

<template>
  <aside
    class="flex w-16 shrink-0 flex-col items-center gap-2 border-r border-(--spectrum-gray-300) bg-(--spectrum-gray-50) py-3"
  >
    <picture class="contents">
      <source media="(prefers-reduced-motion: reduce)" :srcset="`/logo/icon-${theme.color}.svg`" />
      <img
        :src="`/logo/icon-${theme.color}-animated.svg`"
        alt="Viewarr"
        class="mb-2 size-11 shrink-0 select-none"
      />
    </picture>
    <nav
      aria-label="Modules"
      class="flex min-h-0 w-full flex-1 flex-col items-center gap-2 overflow-y-auto"
    >
      <overlay-trigger v-for="module in modules" :key="module.name" triggered-by="hover">
        <sp-button
          slot="trigger"
          icon-only
          size="l"
          :label="module.title"
          :variant="isActive(module.name) ? 'accent' : 'secondary'"
          :style="buttonColors(module)"
          @click="() => nav(module.path)"
        >
          <span
            v-if="module.icon.startsWith('/')"
            slot="icon"
            aria-hidden="true"
            class="size-5.5 bg-current mask-contain mask-center mask-no-repeat"
            :style="{ maskImage: `url(${module.icon})` }"
          />
          <component v-else slot="icon" :is="module.icon" size="l" aria-hidden="true" />
        </sp-button>
        <sp-tooltip slot="hover-content" placeholder="right"> {{ module.title }} </sp-tooltip>
      </overlay-trigger>
    </nav>
    <ThemeSwitcher />
  </aside>
</template>
