<script setup lang="ts">
import { MediaType, type MediaDetailsMediaDetailsTv, type SeasonResponse } from '@/lib/clients/Api'
import MediaSeasonEpisodes from '@/modules/discover/components/MediaSeasonEpisodes.vue'
import {
  useAddToWatchlist,
  useRemoveFromWatchlist,
  useRemoveRequest,
  useWatchlistPending,
} from '@/modules/discover/media'
import { reactive } from 'vue'

type Props = {
  details: MediaDetailsMediaDetailsTv
}

const { details } = defineProps<Props>()

const emit = defineEmits<{ request: [season: number] }>()

const opened = reactive(new Set<number>())

const { mutate: addToWatchlist } = useAddToWatchlist()
const { mutate: removeFromWatchlist } = useRemoveFromWatchlist()

const isWatchlistPending = useWatchlistPending()

const { mutate: removeRequest } = useRemoveRequest()

const onRequestChange = (season: SeasonResponse) => {
  if (season.requested) {
    removeRequest({ id: details.id, type: MediaType.Tv, season: season.seasonNumber })
  } else {
    emit('request', season.seasonNumber)
  }
}

const watchlistText = (season: SeasonResponse) =>
  season.inWatchlist ? 'Remove from Watchlist' : 'Add to Watchlist'

const onWatchlistChange = (season: SeasonResponse) => {
  if (season.inWatchlist) {
    removeFromWatchlist({ id: details.id, type: MediaType.Tv, season: season.seasonNumber })
  } else {
    addToWatchlist({ id: details.id, type: MediaType.Tv, season: season.seasonNumber })
  }
}
</script>

<template>
  <section v-if="details.seasons.length" class="flex flex-col gap-(--spectrum-spacing-200)">
    <h3 class="spectrum-Heading spectrum-Heading--sizeS">Seasons</h3>
    <div>
      <div v-for="(season, index) in details.seasons" :key="season.id" class="relative">
        <div
          class="flex justify-end gap-(--spectrum-spacing-100) py-(--spectrum-spacing-100) sm:absolute sm:top-0 sm:right-0 sm:z-10"
        >
          <sp-button
            v-if="!details.inWatchlist"
            size="s"
            variant="secondary"
            :pending="isWatchlistPending(MediaType.Tv, details.id, season.seasonNumber)"
            @click="onWatchlistChange(season)"
          >
            {{ watchlistText(season) }}
          </sp-button>
          <sp-button
            v-if="!details.requested"
            size="s"
            variant="secondary"
            @click="onRequestChange(season)"
          >
            {{ season.requested ? 'Remove Request' : 'Request Season' }}
          </sp-button>
        </div>
        <sp-accordion>
          <sp-accordion-item
            class="sm:[--mod-accordion-edge-to-text-space:19rem]"
            :class="{ 'border-t-0': index > 0 }"
            :label="`${season.name} (${season.episodeCount} episodes)`"
            @sp-accordion-item-toggle="opened.add(season.seasonNumber)"
          >
            <MediaSeasonEpisodes
              v-if="opened.has(season.seasonNumber)"
              :id="details.id"
              :season="season.seasonNumber"
            />
          </sp-accordion-item>
        </sp-accordion>
      </div>
    </div>
  </section>
</template>
