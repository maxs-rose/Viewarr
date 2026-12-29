<script setup lang="ts">
import type { MediaType } from '@/lib/clients/Api'
import MediaOverview from '@/modules/discover/components/MediaOverview.vue'
import { posterUrl } from '@/modules/discover/media'
import { computed, ref, useTemplateRef } from 'vue'
import { onBeforeRouteLeave } from 'vue-router'

type Props = {
  type: MediaType
  id: number
  posterImage?: string | null
  title: string
  year: string
}

const { type, posterImage, title, year } = defineProps<Props>()

const emit = defineEmits<{ closed: [] }>()

const element = useTemplateRef('content')
const open = ref(false)

const timesClosed = ref(0)
const onClosed = () => {
  open.value = false
  timesClosed.value++
  emit('closed')
}

const poster = computed(() => posterUrl(posterImage))

onBeforeRouteLeave(() => {
  if (!open.value) return true

  open.value = false
  return false
})
</script>

<template>
  <li
    ref="content"
    tabindex="0"
    class="select-none group relative overflow-hidden rounded-lg transition-transform hover:z-10 hover:scale-105 focus:z-10 focus:scale-105 cursor-pointer"
  >
    <sp-asset class="aspect-2/3 h-auto w-full overflow-hidden">
      <img v-if="poster" :src="poster" :alt="title" loading="lazy" class="size-full object-cover" />
      <span v-else class="p-3 text-center text-sm">{{ title }}</span>
    </sp-asset>
    <div
      class="absolute inset-0 flex flex-col justify-end bg-linear-to-t from-black/90 to-black/20 p-3 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus:opacity-100"
    >
      <h2 class="font-bold">{{ title }}</h2>
      <p class="text-sm">{{ year }}</p>
    </div>
  </li>

  <sp-overlay
    :triggerElement="element"
    triggerInteraction="click"
    type="modal"
    :open.prop="open"
    @sp-opened="() => (open = true)"
    @sp-closed="onClosed"
  >
    <MediaOverview :key="timesClosed" :type="type" :id="id" :open="open" />
  </sp-overlay>
</template>
