<script setup lang="ts">
import ProgressBar from '@/components/ProgressBar.vue'
import { DownloadJobStatus, type DownloadResponse } from '@/lib/clients/Api'
import {
  formatByteRate,
  formatBytes,
  formatTimeRemaining,
  isStopped,
  progressOf,
  timeRemainingOf,
} from '@/modules/downloads/downloads'
import DownloadStatusTag from './DownloadStatusTag.vue'

type Props = {
  selected?: string
  removing?: boolean
  downloads: Record<string, DownloadResponse>
}

type Emits = {
  selected: [string]
  abort: [string]
}

const { selected, removing, downloads } = defineProps<Props>()
const emit = defineEmits<Emits>()
</script>

<template>
  <sp-table density="spacious">
    <sp-table-head>
      <sp-table-head-cell>Name</sp-table-head-cell>
      <sp-table-head-cell>Size</sp-table-head-cell>
      <sp-table-head-cell>Progress</sp-table-head-cell>
      <sp-table-head-cell class="w-36 flex-none">Status</sp-table-head-cell>
      <sp-table-head-cell>Seeders</sp-table-head-cell>
      <sp-table-head-cell>Peers</sp-table-head-cell>
      <sp-table-head-cell>Down</sp-table-head-cell>
      <sp-table-head-cell>Time left</sp-table-head-cell>
      <sp-table-head-cell class="w-24 flex-none justify-center text-center">
        Actions
      </sp-table-head-cell>
    </sp-table-head>

    <sp-table-body>
      <sp-table-row
        v-for="(download, id) in downloads"
        :key="id"
        :selected="id === selected"
        @click="emit('selected', id)"
      >
        <sp-table-cell> {{ download.name || '[Pending]' }} </sp-table-cell>
        <sp-table-cell>{{ formatBytes(download.totalLength ?? 0) }}</sp-table-cell>
        <sp-table-cell class="min-w-0 items-center justify-center">
          <ProgressBar
            :indeterminate="
              download.status === DownloadJobStatus.Pending || download.isMetadataDownload
            "
            :progress="progressOf(download)"
            :disabled="isStopped(download)"
          />
        </sp-table-cell>
        <sp-table-cell class="w-36 flex-none">
          <DownloadStatusTag :status="download.status" />
        </sp-table-cell>
        <sp-table-cell>
          {{
            download.isMetadataDownload || download.status === DownloadJobStatus.Downloading
              ? download.seeders
              : 0
          }}
        </sp-table-cell>
        <sp-table-cell>
          {{
            download.isMetadataDownload || download.status === DownloadJobStatus.Downloading
              ? download.connections
              : 0
          }}
        </sp-table-cell>
        <sp-table-cell>
          {{
            download.isMetadataDownload || download.status === DownloadJobStatus.Downloading
              ? formatByteRate(download.downloadSpeed)
              : formatByteRate()
          }}
        </sp-table-cell>
        <sp-table-cell>{{ formatTimeRemaining(timeRemainingOf(download)) }}</sp-table-cell>
        <sp-table-cell class="w-24 flex-none justify-center text-center">
          <overlay-trigger triggered-by="hover" placement="left">
            <sp-button
              slot="trigger"
              variant="negative"
              icon-only
              size="s"
              :disabled="removing"
              :pending="removing"
              :label="`Remove ${download.name}`"
              @click.stop="emit('abort', id)"
            >
              <sp-icon-delete slot="icon" />
            </sp-button>
            <sp-tooltip slot="hover-content">Remove</sp-tooltip>
          </overlay-trigger>
        </sp-table-cell>
      </sp-table-row>
    </sp-table-body>
  </sp-table>
</template>
