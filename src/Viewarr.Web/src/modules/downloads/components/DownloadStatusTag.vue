<script lang="ts">
export const downloadStatuses = [
  {
    value: DownloadJobStatus.Pending,
    label: 'Pending',
    icon: 'sp-icon-clock',
    color: 'text-(--spectrum-notice-visual-color)',
  },
  {
    value: DownloadJobStatus.Downloading,
    label: 'Downloading',
    icon: 'sp-icon-download',
    color: 'text-(--spectrum-informative-visual-color)',
  },
  {
    value: DownloadJobStatus.Finished,
    label: 'Finished',
    icon: 'sp-icon-checkmark-circle',
    color: 'text-(--spectrum-positive-visual-color)',
  },
  {
    value: DownloadJobStatus.Failed,
    label: 'Failed',
    icon: 'sp-icon-alert',
    color: 'text-(--spectrum-negative-visual-color)',
  },
  {
    value: DownloadJobStatus.Cancelled,
    label: 'Cancelled',
    icon: 'sp-icon-cancel',
    color: 'text-(--spectrum-neutral-visual-color)',
  },
] as const
</script>

<script setup lang="ts">
import { DownloadJobStatus } from '@/lib/clients/Api'
import { computed } from 'vue'

type Props = {
  status: DownloadJobStatus
}

const { status } = defineProps<Props>()

const current = computed(() => downloadStatuses.find(({ value }) => value === status)!)
</script>

<template>
  <sp-tag
    size="s"
    role="none"
    class="[--mod-tag-border-color-hover:currentColor] [--mod-tag-border-color:currentColor]"
    :class="current.color"
  >
    <component :is="current.icon" slot="icon" />
    <span class="text-(--spectrum-gray-800)">{{ current.label }}</span>
  </sp-tag>
</template>
