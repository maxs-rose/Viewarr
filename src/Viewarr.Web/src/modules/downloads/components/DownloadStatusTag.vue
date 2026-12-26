<script lang="ts">
export const downloadStatuses = [
  {
    value: 'pending',
    label: 'Pending',
    icon: 'sp-icon-clock',
    color: 'text-(--spectrum-notice-visual-color)',
  },
  {
    value: 'downloading',
    label: 'Downloading',
    icon: 'sp-icon-download',
    color: 'text-(--spectrum-informative-visual-color)',
  },
  {
    value: 'finished',
    label: 'Finished',
    icon: 'sp-icon-checkmark-circle',
    color: 'text-(--spectrum-positive-visual-color)',
  },
  {
    value: 'failed',
    label: 'Failed',
    icon: 'sp-icon-alert',
    color: 'text-(--spectrum-negative-visual-color)',
  },
  {
    value: 'cancelled',
    label: 'Cancelled',
    icon: 'sp-icon-cancel',
    color: 'text-(--spectrum-neutral-visual-color)',
  },
] as const

export type DownloadStatus = (typeof downloadStatuses)[number]['value']
</script>

<script setup lang="ts">
import { computed } from 'vue'

type Props = {
  status: DownloadStatus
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
