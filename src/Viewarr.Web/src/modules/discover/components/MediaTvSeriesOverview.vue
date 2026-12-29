<script setup lang="ts">
import type { MediaDetailsMediaDetailsTv } from '@/lib/clients/Api'
import MediaSeasonEpisodes from '@/modules/discover/components/MediaSeasonEpisodes.vue'
import { reactive } from 'vue'

type Props = {
  details: MediaDetailsMediaDetailsTv
}

const { details } = defineProps<Props>()

const opened = reactive(new Set<number>())
</script>

<template>
  <section v-if="details.seasons.length" class="flex flex-col gap-(--spectrum-spacing-200)">
    <h3 class="spectrum-Heading spectrum-Heading--sizeS">Seasons</h3>
    <div>
      <div v-for="(season, index) in details.seasons" :key="season.id" class="relative">
        <sp-accordion>
          <sp-accordion-item
            class="[--mod-accordion-edge-to-text-space:10rem]"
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
        <sp-button
          size="s"
          variant="secondary"
          class="absolute top-(--spectrum-spacing-100) right-0"
        >
          Request Season
        </sp-button>
      </div>
    </div>
  </section>
</template>
