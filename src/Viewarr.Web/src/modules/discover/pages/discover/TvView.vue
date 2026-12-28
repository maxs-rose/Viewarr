<script setup lang="ts">
import { GenreType } from '@/lib/clients/Api'
import ContentGrid from '@/modules/discover/components/ContentGrid.vue'
import GridContent from '@/modules/discover/components/GridContent.vue'
import MediaToolbar from '@/modules/discover/components/MediaToolbar.vue'
import ScrollTrigger from '@/modules/discover/components/ScrollTrigger.vue'
import {
  keywords,
  tvFilterConfig,
  useDiscoverTv,
  useGenres,
  useMediaFilter,
  useTvStatuses,
} from '@/modules/discover/media'
import { computed } from 'vue'

const posterBase = 'https://image.tmdb.org/t/p/w300_and_h450_face/'
const posterUrl = (path?: string | null) =>
  path ? posterBase + path.replace(/^\//, '') : undefined

const { data: genreData } = useGenres(GenreType.Tv)
const genres = computed(() => genreData.value ?? [])
const { options: statuses } = useTvStatuses()

const { query, filters, sort, activeFilters, clear } = useMediaFilter(genres, statuses)

const {
  data,
  isPending,
  isError,
  isPlaceholderData,
  hasNextPage,
  isFetchingNextPage,
  fetchNextPage,
  refetch,
} = useDiscoverTv(query, filters, sort)

const shows = computed(() => [
  ...new Map(
    data.value?.pages.flatMap((page) => page.data).map((show) => [show.id, show]),
  ).values(),
])
const total = computed(() => data.value?.pages[0]?.pagination.total ?? 0)

const retry = () => (hasNextPage.value ? fetchNextPage() : refetch())
</script>

<template>
  <MediaToolbar
    v-model:query="query"
    v-model:filters="filters"
    v-model:sort="sort"
    search-label="Search TV shows"
    :config="tvFilterConfig"
    :genres="genres"
    :statuses="statuses"
    :keywords="keywords"
    :active-filters="activeFilters"
    :count="total"
    @clear="clear"
  />

  <ContentGrid v-if="shows.length">
    <GridContent
      v-for="show in shows"
      :key="show.id"
      :id="show.id"
      :cover-image="posterUrl(show.posterPath)"
      :title="show.name"
      :year="show.firstAirDate?.slice(0, 4) ?? ''"
      @click="() => console.log('clicked', show.id)"
    />
  </ContentGrid>
  <sp-illustrated-message v-else-if="!isPending && !isError">
    <h2 slot="heading">No matching TV shows</h2>
    <span slot="description">Try different filters or clear them.</span>
  </sp-illustrated-message>

  <div v-if="isPending || isFetchingNextPage" class="flex justify-center p-6">
    <sp-progress-circle indeterminate label="Loading TV shows" />
  </div>
  <div v-else-if="isError" role="alert" class="flex items-center justify-center gap-3 p-6">
    <p>Could not load TV shows.</p>
    <sp-button size="s" variant="secondary" @click="retry">Try again</sp-button>
  </div>
  <ScrollTrigger v-else-if="hasNextPage && !isPlaceholderData" @reach="fetchNextPage()" />
</template>
