<script lang="ts">
import { fetchEventSource } from '@microsoft/fetch-event-source'
import type { DownloadEvent } from '@/lib/clients/Api'
import type { EventBusKey } from '@vueuse/core'
import { onUnmounted, ref } from 'vue'
import { updateDownload } from '../downloads'

export const downloadEvent: EventBusKey<DownloadEvent> = Symbol('download-update')

class RetriableError extends Error {}
class FatalError extends Error {}

const useDownloadEvents = (options: {
  onMessage: (event: DownloadEvent) => void
  onOpen?: () => void
}) => {
  let ctrl: AbortController | undefined
  const open = ref(false)
  const failed = ref(false)

  const start = () => {
    if (ctrl) return

    ctrl = new AbortController()

    fetchEventSource('/api/downloads/events', {
      signal: ctrl.signal,
      openWhenHidden: true,
      onopen: async (e) => {
        if (e.ok) {
          if (options.onOpen) options.onOpen()
          open.value = true

          return
        } else if (e.status >= 400 && e.status < 500 && e.status !== 429) {
          throw new FatalError()
        }

        throw new RetriableError()
      },
      onclose: () => {
        open.value = false
        throw new RetriableError('Stream event closed')
      },
      onmessage: (e) => {
        const eventData = JSON.parse(e.data) as DownloadEvent

        options.onMessage(eventData)
      },
      onerror: (err) => {
        open.value = false
        if (err instanceof FatalError) {
          failed.value = true
          throw err
        }

        return 2_000
      },
    })
  }

  const stop = () => {
    ctrl?.abort()
    ctrl = undefined
    open.value = false
    failed.value = false
  }

  onUnmounted(() => stop())

  return { start, open, failed }
}
</script>

<script setup lang="ts">
import { onMounted, watch } from 'vue'
import { useQueryClient } from '@tanstack/vue-query'

const client = useQueryClient()
const notif = ref(false)

const { start, open, failed } = useDownloadEvents({
  onMessage: (e) => {
    if (e.$type === 'DownloadProgressUpdated') updateDownload(e.id, client)
  },
  onOpen: () => {
    client.invalidateQueries({ queryKey: ['downloads'] })
  },
})

onMounted(async () => start())

watch(failed, (e) => (notif.value = e), { immediate: true })
</script>

<template>
  <div v-if="!failed && !open" class="w-full h-full flex flex-row items-center justify-center">
    <sp-progress-circle indeterminate label="Loading downloads" />
  </div>
  <slot v-else />

  <sp-toast class="fixed bottom-4 right-4" :open="notif" variant="error">
    Failed to make SSE connection for updates
  </sp-toast>
</template>
