<script setup lang="ts">
import FileTree, { buildFileTree } from '@/components/FileTree.vue'
import ProgressBar from '@/components/ProgressBar.vue'
import DownloadStatusTag from '@/modules/downloads/components/DownloadStatusTag.vue'
import { downloads, formatBytes, isStopped, progressOf } from '@/modules/downloads/downloads'
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const tab = ref('general')

const download = computed(() => downloads.find(({ id }) => id === route.params.id))

const details = computed(() => {
  if (!download.value) return []

  const { completedLength, totalLength, downloadSpeed, dir, infoHash } = download.value
  return [
    {
      label: 'Downloaded',
      value: `${formatBytes(completedLength)} of ${formatBytes(totalLength)}`,
    },
    { label: 'Down speed', value: `${formatBytes(downloadSpeed)}/s` },
    { label: 'Save path', value: dir },
    { label: 'Info hash', value: infoHash },
  ]
})

const files = computed(() =>
  download.value ? buildFileTree(download.value.files, download.value.dir) : [],
)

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
      :label="`Details for ${download.name}`"
      :selected="tab"
      @change="tabSelected"
    >
      <sp-tab label="General" value="general" />
      <sp-tab label="Content" value="content" />

      <sp-tab-panel value="general" class="min-h-0 flex-1 flex-col gap-4 overflow-y-auto py-4">
        <ProgressBar
          :indeterminate="download.status === 'pending'"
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
        <FileTree :key="download.id" :nodes="files" />
      </sp-tab-panel>
    </sp-tabs>
    <p v-else class="py-4 text-(--spectrum-gray-600)">Download not found.</p>

    <sp-close-button label="Close details" class="absolute top-2 right-3" @click="close" />
  </div>
</template>
