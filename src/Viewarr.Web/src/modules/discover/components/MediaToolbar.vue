<script setup lang="ts">
import type { DiscoverSort, Genre, TvStatus } from '@/lib/clients/Api'
import MediaFilters from '@/modules/discover/components/MediaFilters.vue'
import MediaSearch from '@/modules/discover/components/MediaSearch.vue'
import {
  useDiscoverSorts,
  type FilterConfig,
  type Filters,
  type Option,
} from '@/modules/discover/media'
import { ref, useId } from 'vue'

type Props = {
  searchLabel: string
  config: FilterConfig
  genres: Genre[]
  statuses: Option<TvStatus>[]
  keywords: string[]
  activeFilters: { label: string; reset: Partial<Filters> }[]
  count: number
}

const { searchLabel, config, genres, statuses, keywords, activeFilters, count } =
  defineProps<Props>()
const emit = defineEmits<{ clear: [] }>()
const query = defineModel<string>('query', { required: true })
const filters = defineModel<Filters>('filters', { required: true })
const sort = defineModel<DiscoverSort>('sort', { required: true })

const { options: sortOptions } = useDiscoverSorts()
const sortId = useId()
const open = ref(false)

const remove = (reset: Partial<Filters>) => {
  filters.value = { ...filters.value, ...reset }
}
</script>

<template>
  <div
    class="sticky -top-6 z-20 -mx-6 -mt-6 mb-4 flex flex-col gap-3 bg-(--spectrum-gray-25) px-6 pt-6 pb-3"
  >
    <div class="flex flex-wrap items-center gap-x-6 gap-y-3">
      <MediaSearch v-model="query" :label="searchLabel" class="max-w-sm min-w-60 flex-1" />

      <div class="flex items-center gap-2">
        <sp-field-label :for="sortId" side-aligned="start">Sort by</sp-field-label>
        <sp-picker
          :id="sortId"
          label="Sort by"
          :value="sort"
          @change="
            (event: Event) => (sort = (event.target as HTMLInputElement).value as DiscoverSort)
          "
        >
          <sp-menu-item v-for="option in sortOptions" :key="option.value" :value="option.value">
            {{ option.label }}
          </sp-menu-item>
        </sp-picker>
      </div>

      <sp-action-button :aria-expanded="open" @click="open = !open">
        <sp-icon-filter slot="icon" />
        Filters{{ activeFilters.length ? ` (${activeFilters.length})` : '' }}
      </sp-action-button>
    </div>

    <div class="flex min-h-8 flex-wrap items-center gap-3">
      <p role="status" class="text-sm text-(--spectrum-gray-600)">
        {{ count }} {{ count === 1 ? 'result' : 'results' }}
      </p>
      <sp-tags v-if="activeFilters.length" aria-label="Applied filters">
        <sp-tag
          v-for="filter in activeFilters"
          :key="filter.label"
          deletable
          @delete.prevent="remove(filter.reset)"
        >
          {{ filter.label }}
        </sp-tag>
      </sp-tags>
      <sp-action-button v-if="query || activeFilters.length" quiet @click="emit('clear')">
        Clear all
      </sp-action-button>
    </div>
  </div>

  <sp-underlay class="z-30" :open="open" @click="open = false" />

  <sp-overlay type="manual" :open="open" @sp-closed.self="open = false">
    <MediaFilters
      v-model="filters"
      :config="config"
      :genres="genres"
      :statuses="statuses"
      :keywords="keywords"
      :active-count="activeFilters.length"
      @clear="emit('clear')"
    />
  </sp-overlay>
</template>
