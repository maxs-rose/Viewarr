<script setup lang="ts">
import AppPage from '@/layout/AppPage.vue'
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

// The sidebar item matching the current route, e.g. 'tv' for 'discover-tv'.
const page = computed(() => String(route.name).replace('discover-', ''))

const nav = async (page: string) => {
  await router.push({ name: `discover-${page}` })
}

type Item = { key: string; label: string; icon: string; color: string }

const sections: Record<string, { label: string; items: Item[] }> = {
  discover: {
    label: 'Discover',
    items: [
      {
        key: 'tv',
        label: 'TV',
        icon: 'sp-icon-device-desktop',
        color: 'text-(--spectrum-informative-visual-color)',
      },
      {
        key: 'movies',
        label: 'Movies',
        icon: 'sp-icon-movie-camera',
        color: 'text-(--spectrum-purple-visual-color)',
      },
    ],
  },
  manage: {
    label: 'Manage',
    items: [
      {
        key: 'requests',
        label: 'Requests',
        icon: 'sp-icon-add-circle',
        color: 'text-(--spectrum-notice-visual-color)',
      },
      {
        key: 'blocklist',
        label: 'Blocklist',
        icon: 'sp-icon-cancel',
        color: 'text-(--spectrum-negative-visual-color)',
      },
      {
        key: 'settings',
        label: 'Settings',
        icon: 'sp-icon-settings',
        color: 'text-(--spectrum-neutral-visual-color)',
      },
    ],
  },
}
</script>

<template>
  <AppPage title="Discover">
    <template #sidebar>
      <sp-sidenav class="w-full" manage-tab-index :value="page">
        <sp-sidenav-item
          label="Home"
          value="home"
          :selected="page === 'home'"
          @click="() => nav('home')"
        >
          <sp-icon-home slot="icon" class="text-(--spectrum-neutral-visual-color)" />
        </sp-sidenav-item>

        <sp-sidenav-heading v-for="(section, key) in sections" :key="key" :label="section.label">
          <sp-sidenav-item
            v-for="item in section.items"
            :key="`${key}-${item.key}`"
            :label="item.label"
            :value="item.key"
            :selected="page === item.key"
            @click="() => nav(item.key)"
          >
            <component :is="item.icon" slot="icon" :class="item.color" />
          </sp-sidenav-item>
        </sp-sidenav-heading>
      </sp-sidenav>
    </template>

    <RouterView />
  </AppPage>
</template>
