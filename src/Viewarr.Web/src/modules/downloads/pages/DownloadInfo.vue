<script setup lang="ts">
import FileTree, { buildFileTree } from '@/components/FileTree.vue'
import ProgressBar from '@/components/ProgressBar.vue'
import { DownloadJobStatus } from '@/lib/clients/Api'
import DownloadStatusTag from '@/modules/downloads/components/DownloadStatusTag.vue'
import {
  fileProgressOf,
  formatByteRate,
  formatBytes,
  formatTimeRemaining,
  isStopped,
  progressOf,
  timeRemainingOf,
  useDownload,
} from '@/modules/downloads/downloads'
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const id = computed(() => route.params.id as string)
const { data: download } = useDownload(id)

const tab = ref('general')

const details = computed(() => {
  if (!download.value) return []

  const {
    status,
    isMetadataDownload,
    completedLength,
    totalLength,
    downloadSpeed,
    connections,
    seeders,
    dir,
  } = download.value
  return [
    {
      label: 'Downloaded',
      value: `${formatBytes(completedLength ?? 0)} of ${formatBytes(totalLength ?? 0)}`,
    },
    {
      label: 'Seeders',
      value: isMetadataDownload || status === DownloadJobStatus.Downloading ? seeders : 0,
    },
    {
      label: 'Peers',
      value: isMetadataDownload || status === DownloadJobStatus.Downloading ? connections : 0,
    },
    {
      label: 'Down speed',
      value:
        isMetadataDownload || status === DownloadJobStatus.Downloading
          ? formatByteRate(downloadSpeed)
          : formatByteRate(),
    },
    { label: 'Time left', value: formatTimeRemaining(timeRemainingOf(download.value)) },
    { label: 'Save path', value: dir },
  ]
})

const files = computed(() => {
  const current = download.value
  if (!current) return []

  return buildFileTree(
    current.files.map((file) => ({ path: file.path, progress: fileProgressOf(file, current) })),
    current.dir,
  )
})

const tabSelected = (event: Event) => {
  tab.value = (event.target as HTMLElementTagNameMap['sp-tabs']).selected
}

const close = () => router.push({ name: 'downloads' })
</script>

<template>
  <div class="relative h-full px-3">
    <sp-tabs
      v-if="download"
      class="flex h-full flex-col"
      :label="`Details for ${download.name ?? '[Pending]'}`"
      :selected="tab"
      @change="tabSelected"
    >
      <sp-tab label="General" value="general" />
      <sp-tab label="Content" value="content" />

      <sp-tab-panel value="general" class="min-h-0 flex-1 flex-col gap-4 overflow-y-auto py-4">
        <ProgressBar
          :indeterminate="
            download.status === DownloadJobStatus.Pending || download.isMetadataDownload
          "
          :progress="progressOf(download)"
          :disabled="isStopped(download)"
          :percentage="false"
        />
        <dl class="grid grid-cols-[max-content_1fr] items-center gap-x-6 gap-y-2">
          <dt class="text-(--spectrum-gray-600)">Status</dt>
          <dd><DownloadStatusTag :status="download.status" /></dd>
          <template v-for="{ label, value } in details" :key="label">
            <dt class="text-(--spectrum-gray-600)">{{ label }}</dt>
            <dd class="min-w-0 break-all">{{ value }}</dd>
          </template>
        </dl>
      </sp-tab-panel>

      <sp-tab-panel value="content" class="min-h-0 flex-1 flex-col overflow-y-auto py-4">
        <FileTree :key="id" :nodes="files" :disabled="isStopped(download)" />
      </sp-tab-panel>
    </sp-tabs>
    <p v-else class="py-4 text-(--spectrum-gray-600)">Download not found.</p>

    <sp-close-button label="Close details" class="absolute top-2 right-3" @click="close" />
  </div>
</template>
