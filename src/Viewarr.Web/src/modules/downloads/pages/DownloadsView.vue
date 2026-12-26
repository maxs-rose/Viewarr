<script setup lang="ts">
import ProgressBar from '@/components/ProgressBar.vue'
import AppPage from '@/layout/AppPage.vue'
import DownloadStatusTag, {
  downloadStatuses,
} from '@/modules/downloads/components/DownloadStatusTag.vue'
import {
  downloads,
  formatBytes,
  isStopped,
  progressOf,
  removeDownload,
} from '@/modules/downloads/downloads'
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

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

const filterSelected = (event: Event) => {
  selected.value = (event.target as HTMLElementTagNameMap['sp-sidenav']).value as Filter
}

const downloadSelected = async (id: string) => {
  await router.push({ name: 'downloads-info', params: { id } })
}

const downloadRemoved = async (id: string) => {
  removeDownload(id)
  // Close the details if they were showing this download.
  if (route.params.id === id) await router.replace({ name: 'downloads' })
}
</script>

<template>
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
              0
            </span>
          </sp-sidenav-item>
        </sp-sidenav-heading>
      </sp-sidenav>
    </template>

    <sp-table density="spacious">
      <sp-table-head>
        <sp-table-head-cell>Name</sp-table-head-cell>
        <sp-table-head-cell>Size</sp-table-head-cell>
        <sp-table-head-cell>Progress</sp-table-head-cell>
        <sp-table-head-cell class="w-36 flex-none">Status</sp-table-head-cell>
        <sp-table-head-cell>Down</sp-table-head-cell>
        <sp-table-head-cell class="w-24 flex-none justify-center text-center"
          >Actions</sp-table-head-cell
        >
      </sp-table-head>

      <sp-table-body>
        <sp-table-row
          v-for="download in downloads"
          :key="download.id"
          :selected="download.id === route.params.id"
          @click="downloadSelected(download.id)"
        >
          <sp-table-cell> {{ download.name }} </sp-table-cell>
          <sp-table-cell>{{ formatBytes(download.totalLength) }}</sp-table-cell>
          <sp-table-cell class="min-w-0 items-center justify-center">
            <ProgressBar
              :indeterminate="download.status === 'pending'"
              :progress="progressOf(download)"
              :disabled="isStopped(download)"
            />
          </sp-table-cell>
          <sp-table-cell class="w-36 flex-none">
            <DownloadStatusTag :status="download.status" />
          </sp-table-cell>
          <sp-table-cell>{{ formatBytes(download.downloadSpeed) }}/s</sp-table-cell>
          <sp-table-cell class="w-24 flex-none justify-center text-center">
            <overlay-trigger triggered-by="hover" placement="left">
              <sp-button
                slot="trigger"
                variant="negative"
                icon-only
                size="s"
                :label="`Remove ${download.name}`"
                @click.stop="downloadRemoved(download.id)"
              >
                <sp-icon-delete slot="icon" />
              </sp-button>
              <sp-tooltip slot="hover-content">Remove</sp-tooltip>
            </overlay-trigger>
          </sp-table-cell>
        </sp-table-row>
      </sp-table-body>
    </sp-table>

    <template v-if="route.params.id" #panel>
      <RouterView />
    </template>

    <template #footer>
      <p>DHT Nodes: 100</p>
      <sp-divider vertical size="m" class="h-auto self-stretch" />
      <p><sp-icon-download size="s" /> 10 Mb/s</p>
    </template>
  </AppPage>
</template>
