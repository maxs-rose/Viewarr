<script setup lang="ts">
import type { MediaType, TvStatus } from '@/lib/clients/Api'
import ContentGrid from '@/modules/discover/components/ContentGrid.vue'
import GridContent from '@/modules/discover/components/GridContent.vue'
import MediaToolbar from '@/modules/discover/components/MediaToolbar.vue'
import ScrollTrigger from '@/modules/discover/components/ScrollTrigger.vue'
import {
  keywords,
  useGenres,
  useMediaFilter,
  type FilterConfig,
  type Option,
  type useDiscoverTv,
} from '@/modules/discover/media'
import { computed } from 'vue'

type Props = {
  type: MediaType
  /** What is listed, in the plural, e.g. 'TV shows'. */
  noun: string
  config: FilterConfig
  statuses?: Option<TvStatus>[]
  /** The query for the pages, such as useDiscoverTv. */
  discover: typeof useDiscoverTv
}

const { type, noun, config, statuses = [], discover } = defineProps<Props>()

const { data: genreData } = useGenres(type)
const genres = computed(() => genreData.value ?? [])

const { query, filters, sort, activeFilters, clear } = useMediaFilter(genres, () => statuses)

const {
  data,
  isPending,
  isError,
  isPlaceholderData,
  hasNextPage,
  isFetchingNextPage,
  fetchNextPage,
  refetch,
} = discover(query, filters, sort)

const items = computed(() => [
  ...new Map(
    data.value?.pages.flatMap((page) => page.data).map((item) => [item.id, item]),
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
    :search-label="`Search ${noun}`"
    :config="config"
    :genres="genres"
    :statuses="statuses"
    :keywords="keywords"
    :active-filters="activeFilters"
    :count="total"
    @clear="clear"
  />

  <ContentGrid v-if="items.length">
    <GridContent
      v-for="item in items"
      :key="item.id"
      :type="type"
      :id="item.id"
      :poster-image="item.posterPath"
      :title="item.title"
      :year="item.year"
    />
  </ContentGrid>
  <sp-illustrated-message v-else-if="!isPending && !isError">
    <h2 slot="heading">No matching {{ noun }}</h2>
    <span slot="description">Try different filters or clear them.</span>
  </sp-illustrated-message>

  <div v-if="isPending || isFetchingNextPage" class="flex justify-center p-6">
    <sp-progress-circle indeterminate :label="`Loading ${noun}`" />
  </div>
  <div v-else-if="isError" role="alert" class="flex items-center justify-center gap-3 p-6">
    <p>Could not load {{ noun }}.</p>
    <sp-button size="s" variant="secondary" @click="retry">Try again</sp-button>
  </div>
  <ScrollTrigger v-else-if="hasNextPage && !isPlaceholderData" @reach="fetchNextPage()" />
</template>
