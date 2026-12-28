<script setup lang="ts">
import ContentGrid from '@/modules/discover/components/ContentGrid.vue'
import GridContent from '@/modules/discover/components/GridContent.vue'
import MediaToolbar from '@/modules/discover/components/MediaToolbar.vue'
import {
  languages,
  providersByRegion,
  tvFilterConfig,
  useMediaFilter,
} from '@/modules/discover/media'

const words = [
  'Shadow',
  'River',
  'Midnight',
  'Harbor',
  'Crown',
  'Echo',
  'Frontier',
  'Garden',
  'Signal',
  'Winter',
  'Iron',
  'Paper',
  'Lantern',
  'Orchard',
  'Station',
  'Kingdom',
  'Detective',
  'Voyage',
  'of',
  'the',
  'and',
  'Last',
  'Silent',
  'Electric',
  'Forgotten',
  'Extraordinary',
]
const keywordPool = ['anime', 'based on a book', 'heist', 'small town', 'superhero', 'time travel']

const randomInt = (min: number, max: number) => min + Math.floor(Math.random() * (max - min + 1))
const pick = <T>(values: readonly T[]) => values[randomInt(0, values.length - 1)]!
const some = <T>(values: readonly T[]) => [...new Set([pick(values), pick(values)])]
const twoDigits = (value: number) => String(value).padStart(2, '0')

const randomTitle = () => Array.from({ length: randomInt(1, 8) }, () => pick(words)).join(' ')
const randomDate = () =>
  `${randomInt(1960, 2026)}-${twoDigits(randomInt(1, 12))}-${twoDigits(randomInt(1, 28))}`

// Test data until shows come from the API.
const shows = Array.from({ length: 120 }, (_, id) => ({
  id,
  title: randomTitle(),
  date: randomDate(),
  genres: some(tvFilterConfig.genres),
  status: pick(tvFilterConfig.statuses),
  keywords: some(keywordPool),
  language: pick(languages).value,
  rating: pick(tvFilterConfig.ratings),
  runtime: randomInt(10, 90),
  score: randomInt(10, 100) / 10,
  votes: randomInt(0, 1500),
  providers: Object.fromEntries(
    Object.entries(providersByRegion).map(([region, names]) => [region, some(names)]),
  ),
}))

const { query, filters, sort, keywords, results, activeFilters, clear } = useMediaFilter(shows)
</script>

<template>
  <MediaToolbar
    v-model:query="query"
    v-model:filters="filters"
    v-model:sort="sort"
    search-label="Search TV shows"
    :config="tvFilterConfig"
    :keywords="keywords"
    :active-filters="activeFilters"
    :count="results.length"
    @clear="clear"
  />

  <ContentGrid v-if="results.length">
    <GridContent
      v-for="show in results"
      :key="show.id"
      :id="show.id"
      coverImage="https://picsum.photos/300/450"
      :title="show.title"
      :year="show.date.slice(0, 4)"
      @click="() => console.log('clicked', show.id)"
    />
  </ContentGrid>
  <sp-illustrated-message v-else>
    <h2 slot="heading">No matching TV shows</h2>
    <span slot="description">Try a different search or clear the filters.</span>
  </sp-illustrated-message>
</template>
