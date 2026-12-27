<script setup lang="ts">
import AppPage from '@/layout/AppPage.vue'
import { downloadStatuses } from '@/modules/downloads/components/DownloadStatusTag.vue'
import {
  formatByteRate,
  useDhtNodes,
  useDownloads,
  useRemoveDownload,
} from '@/modules/downloads/downloads'
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import DownloadTable from '../components/DownloadTable.vue'
import DownloadEventProvider from '../providers/DownloadEventProvider.vue'

const route = useRoute()
const router = useRouter()

const filters = [
  {
    value: 'all',
    label: 'All',
    icon: 'sp-icon-view-list',
    color: 'text-(--spectrum-neutral-visual-color)',
  },
  ...downloadStatuses,
] as const

type Filter = (typeof filters)[number]['value']

const selected = ref<Filter>('all')
const { data: dhtNodes } = useDhtNodes()
const { data: downloads, byStatus: downloadsByStatus, downloadSpeed } = useDownloads()
const { mutate: removeDownload, isPending: isRemoving } = useRemoveDownload()

const filterSelected = (event: Event) => {
  selected.value = (event.target as HTMLElementTagNameMap['sp-sidenav']).value as Filter
}

const onSelected = async (id: string) => {
  await router.push({ name: 'downloads-info', params: { id } })
}

const selectedDownloads = computed(() => downloadsByStatus.value[selected.value])

const onRemove = async (id: string) => {
  removeDownload(
    { id },
    {
      onSuccess: async (_, { id }) => {
        if (route.params.id === id) await router.replace({ name: 'downloads' })
      },
    },
  )
}
</script>

<template>
  <DownloadEventProvider>
    <AppPage title="Downloads">
      <template #sidebar>
        <sp-sidenav
          class="w-full"
          label="Filter downloads"
          manage-tab-index
          :value="selected"
          @change="filterSelected"
        >
          <sp-sidenav-heading label="Status">
            <sp-sidenav-item
              v-for="filter in filters"
              :key="filter.value"
              :value="filter.value"
              :label="filter.label"
            >
              <component :is="filter.icon" slot="icon" :class="filter.color" />
              <span class="absolute top-1/2 right-3 -translate-y-1/2 text-(--spectrum-gray-600)">
                {{ Object.entries(downloadsByStatus[filter.value]).length }}
              </span>
            </sp-sidenav-item>
          </sp-sidenav-heading>
        </sp-sidenav>
      </template>

      <DownloadTable
        :downloads="selectedDownloads"
        :removing="isRemoving"
        @abort="onRemove"
        @selected="onSelected"
      />

      <template v-if="route.params.id" #panel>
        <RouterView />
      </template>

      <template #footer>
        <p>DHT v4 {{ dhtNodes?.iPv4 ?? 0 }}</p>
        <sp-divider vertical size="m" class="h-auto self-stretch" />
        <p>DHT v6 {{ dhtNodes?.iPv6 ?? 0 }}</p>
        <sp-divider vertical size="m" class="h-auto self-stretch" />
        <p><sp-icon-download size="s" /> {{ formatByteRate(downloadSpeed) }}</p>
      </template>
    </AppPage>
  </DownloadEventProvider>
</template>
