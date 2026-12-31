<script setup lang="ts">
import type { MediaType } from '@/lib/clients/Api'
import MediaLoding from '@/modules/discover/components/MediaLoding.vue'
import RequestDialog from '@/modules/discover/components/RequestDialog.vue'
import MediaTvSeriesOverview from '@/modules/discover/components/MediaTvSeriesOverview.vue'
import {
  heroUrl,
  posterUrl,
  useAddToWatchlist,
  useMedia,
  useRemoveFromWatchlist,
  useRemoveRequest,
  useWatchlistPending,
} from '@/modules/discover/media'
import type { Button } from '@spectrum-web-components/button'
import type { DialogWrapper } from '@spectrum-web-components/dialog'
import { computed, ref, useTemplateRef, watch } from 'vue'

type Props = {
  id: number
  type: MediaType
  open: boolean
}

const { id, type, open } = defineProps<Props>()
const { isPending, data } = useMedia(type, id, () => open)
const { mutate: addToWatchlist } = useAddToWatchlist()
const { mutate: removeFromWatchlist } = useRemoveFromWatchlist()
const watchlistText = computed(() =>
  data.value?.inWatchlist ? 'Remove from Watchlist' : 'Add to Watchlist',
)

const isWatchlistPending = useWatchlistPending()
const dialog = useTemplateRef<DialogWrapper>('dialog')

watch(
  () => isWatchlistPending(type, id),
  async (pending) => {
    await dialog.value?.updateComplete
    const button = dialog.value?.shadowRoot?.querySelector<Button>('sp-button[variant="primary"]')
    if (button) button.pending = pending
  },
  { flush: 'post' },
)

const { mutate: removeRequest } = useRemoveRequest()

const requestText = computed(() => {
  if (data.value?.type !== 'MediaDetailsTv') return undefined
  return data.value.requested ? 'Remove Request' : 'Request'
})

const requestSeason = ref<number>()
const requestOpen = ref(false)
const attempt = ref(0)

const openRequest = (season?: number) => {
  attempt.value++
  requestSeason.value = season
  requestOpen.value = true
}

const onRequestChange = () => {
  if (!data.value) return

  if (data.value.requested) removeRequest({ id: data.value.id, type })
  else openRequest()
}

const poster = computed(() => posterUrl(data.value?.posterPath))
const backdrop = computed(() => heroUrl(data.value?.backdropPath))
const year = computed(() => data.value?.releaseDate?.slice(0, 4))
const originalTitle = computed(() => {
  const { title, originalTitle } = data.value ?? {}
  return originalTitle !== title ? originalTitle : undefined
})

const languages = new Intl.DisplayNames(undefined, { type: 'language' })
const dates = new Intl.DateTimeFormat(undefined, { dateStyle: 'long', timeZone: 'UTC' })

const formatRuntime = (minutes: number) => {
  const hours = Math.floor(minutes / 60)
  return hours ? `${hours}h ${minutes % 60}m` : `${minutes}m`
}

const facts = computed(() => {
  const media = data.value
  if (!media) return []

  const { releaseDate, originalLanguage } = media
  const all: [label: string, value: string | number | null | undefined][] = [
    [
      media.type === 'MediaDetailsTv' ? 'First aired' : 'Release date',
      releaseDate && dates.format(new Date(releaseDate)),
    ],
    ['Original language', originalLanguage && languages.of(originalLanguage)],
  ]

  if (media.type === 'MediaDetailsTv') {
    all.push(['Seasons', media.numberOfSeasons], ['Episodes', media.numberOfEpisodes])
  } else {
    all.push(['Runtime', media.runtime ? formatRuntime(media.runtime) : null])
  }

  return all.filter(([, value]) => value)
})

const score = computed(() => {
  const { voteAverage = 0, voteCount } = data.value ?? {}
  if (!voteCount) return undefined

  return {
    progress: Math.round(voteAverage * 10),
    label: `User score (${voteCount.toLocaleString()} votes)`,
  }
})

const onWatchlistChange = () => {
  if (!data.value) return

  if (data.value.inWatchlist) {
    removeFromWatchlist({ id: data.value.id, type })
  } else {
    addToWatchlist({ id: data.value.id, type })
  }
}
</script>

<template>
  <sp-dialog-wrapper
    ref="dialog"
    :headline="data?.title"
    :headlineVisibility="isPending ? 'none' : undefined"
    dismissable
    underlay
    mode="fullscreen"
    cancelLabel="Close"
    :secondaryLabel="isPending || !data ? undefined : watchlistText"
    :confirmLabel="isPending ? undefined : requestText"
    @secondary="onWatchlistChange"
    @confirm="onRequestChange"
  >
    <div v-if="!isPending && data" class="relative isolate">
      <img
        :src="backdrop"
        class="absolute top-0 inset-x-0 -z-10 h-[min(60vh,560px)] w-full object-cover object-top opacity-60 mask-b-from-30% mask-b-to-100% rounded-(--spectrum-corner-radius-200)"
      />

      <div
        class="flex flex-col items-center gap-(--spectrum-spacing-400) pt-[min(10vh,96px)] text-center sm:flex-row sm:items-end sm:pt-[min(30vh,280px)] sm:text-left"
      >
        <img
          :src="poster"
          :alt="data.title"
          class="aspect-2/3 w-36 flex-none sm:w-40 lg:w-50 object-cover rounded-(--spectrum-corner-radius-200)"
        />
        <div
          class="flex min-w-0 max-w-full flex-col items-center gap-(--spectrum-spacing-200) wrap-break-word sm:items-start"
        >
          <sp-badge v-if="data.status" variant="informative">{{ data.status }}</sp-badge>
          <h1
            class="spectrum-Heading spectrum-Heading--sizeL lg:[--mod-heading-font-size:var(--spectrum-heading-size-xl)]"
          >
            {{ data.title }}
            <span v-if="year" class="spectrum-Heading--light text-(--spectrum-gray-700)">
              ({{ year }})
            </span>
          </h1>
          <h2
            v-if="originalTitle"
            class="spectrum-Body spectrum-Body--sizeL text-(--spectrum-gray-700)"
          >
            {{ originalTitle }}
          </h2>
          <sp-tags v-if="data.genres?.length" class="justify-center sm:justify-start">
            <sp-tag v-for="genre in data.genres" :key="genre.id" readonly>
              {{ genre.name }}
            </sp-tag>
          </sp-tags>
        </div>
      </div>

      <div class="flex flex-col gap-(--spectrum-spacing-400) pt-(--spectrum-spacing-500)">
        <section
          v-if="data.tagline || data.overview"
          class="flex max-w-3xl flex-col gap-(--spectrum-spacing-200)"
        >
          <p
            v-if="data.tagline"
            class="spectrum-Body spectrum-Body--sizeL text-(--spectrum-gray-700) italic"
          >
            {{ data.tagline }}
          </p>
          <template v-if="data.overview">
            <h3 class="spectrum-Heading spectrum-Heading--sizeS">Overview</h3>
            <p class="spectrum-Body spectrum-Body--sizeM">{{ data.overview }}</p>
          </template>
        </section>

        <sp-divider size="s" />

        <sp-meter v-if="score" :progress="score.progress" :label="score.label" size="l" />

        <dl class="grid grid-cols-2 gap-(--spectrum-spacing-400) md:grid-cols-3">
          <div v-for="[label, value] in facts" :key="label">
            <dt><sp-field-label>{{ label }}</sp-field-label></dt>
            <dd class="spectrum-Body spectrum-Body--sizeM">{{ value }}</dd>
          </div>
        </dl>

        <MediaTvSeriesOverview
          v-if="data.type === 'MediaDetailsTv'"
          :details="data"
          @request="openRequest"
        />
      </div>

      <sp-overlay
        type="modal"
        :open.prop="requestOpen"
        @sp-opened.stop
        @sp-closed.stop.self="() => (requestOpen = false)"
        @close.stop
      >
        <RequestDialog
          v-if="attempt"
          :key="attempt"
          :type="type"
          :id="id"
          :season="requestSeason"
          @close="() => (requestOpen = false)"
        />
      </sp-overlay>
    </div>
    <MediaLoding v-else />
  </sp-dialog-wrapper>
</template>
