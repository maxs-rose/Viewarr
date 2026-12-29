<script setup lang="ts">
import { stillUrl, useSeason } from '@/modules/discover/media'

type Props = {
  id: number
  season: number
}

const { id, season } = defineProps<Props>()
const { data, isPending, isError, refetch } = useSeason(id, season)

const dates = new Intl.DateTimeFormat(undefined, { dateStyle: 'medium', timeZone: 'UTC' })

const summary = (airDate?: string | null, runtime?: number | null) =>
  [airDate && dates.format(new Date(airDate)), runtime && `${runtime}m`].filter(Boolean).join(' · ')

const today = new Date().toLocaleDateString('en-GB')
const hasAired = (airDate?: string | null) => !!airDate && airDate <= today
</script>

<template>
  <div v-if="isPending" class="flex justify-center p-(--spectrum-spacing-300)">
    <sp-progress-circle indeterminate label="Loading episodes" />
  </div>

  <div v-else-if="isError" role="alert" class="flex items-center gap-(--spectrum-spacing-200)">
    <p class="spectrum-Body spectrum-Body--sizeS">Could not load episodes.</p>
    <sp-button size="s" variant="secondary" @click="() => refetch()">Try again</sp-button>
  </div>

  <p v-else-if="!data?.length" class="spectrum-Body spectrum-Body--sizeS">No episodes yet.</p>

  <ol v-else class="flex flex-col gap-(--spectrum-spacing-400)">
    <li
      v-for="episode in data"
      :key="episode.id"
      class="flex flex-col gap-(--spectrum-spacing-200) sm:flex-row"
    >
      <div
        v-if="!hasAired(episode.airDate)"
        class="flex aspect-video w-full flex-none flex-col items-center justify-center gap-(--spectrum-spacing-100) self-start rounded-(--spectrum-corner-radius-100) bg-(--spectrum-gray-100) text-(--spectrum-gray-700) sm:w-48"
      >
        <sp-icon-clock size="l" aria-hidden="true" />
        <span class="spectrum-Detail spectrum-Detail--sizeM">Not yet aired</span>
      </div>
      <img
        v-else-if="episode.stillPath"
        :src="stillUrl(episode.stillPath)"
        alt=""
        loading="lazy"
        class="aspect-video w-full flex-none rounded-(--spectrum-corner-radius-100) object-cover sm:w-48"
      />

      <div class="min-w-0">
        <h4 class="spectrum-Heading spectrum-Heading--sizeXS">
          {{ episode.episodeNumber }}. {{ episode.name }}
        </h4>
        <p class="spectrum-Detail spectrum-Detail--sizeM text-(--spectrum-gray-700)">
          {{ summary(episode.airDate, episode.runtime) }}
        </p>
        <p class="spectrum-Body spectrum-Body--sizeS">{{ episode.overview }}</p>
      </div>
    </li>
  </ol>
</template>
