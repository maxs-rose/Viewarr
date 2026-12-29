<script setup lang="ts">
import type { Genre, TvLanguage, TvStatus, WatchRegion } from '@/lib/clients/Api'
import MultiSelect from '@/modules/discover/components/MultiSelect.vue'
import RangeFilter from '@/modules/discover/components/RangeFilter.vue'
import ToggleGroup from '@/modules/discover/components/ToggleGroup.vue'
import {
  isDate,
  providersByRegion,
  ranges,
  type FilterConfig,
  type Filters,
  type Option,
  useStreamingServices,
  useTvLanguages,
  useTvRatings,
  useWatchRegions,
} from '@/modules/discover/media'
import { computed, useId } from 'vue'

type Props = {
  config: FilterConfig
  genres: Genre[]
  statuses: Option<TvStatus>[]
  keywords: string[]
  activeCount: number
}

const { config, genres, statuses, keywords, activeCount } = defineProps<Props>()
const emit = defineEmits<{ clear: [] }>()
const filters = defineModel<Filters>({ required: true })

const { options: languages } = useTvLanguages()
const { options: ratings } = useTvRatings()
const { options: regions } = useWatchRegions()
const { values: serviceNames } = useStreamingServices()

const id = useId()
const dates = [
  { key: 'from', label: 'From' },
  { key: 'to', label: 'To' },
] as const

const genreOptions = computed(() => genres.map(({ id, name }) => ({ value: id, label: name })))
const keywordOptions = computed(() => keywords.map((word) => ({ value: word, label: word })))

const valueOf = (event: Event) => (event.target as HTMLInputElement).value

const providers = computed(() => providersByRegion[filters.value.region])
const providerOptions = computed(() =>
  providers.value.map((id) => ({ value: id, label: serviceNames[id] ?? String(id) })),
)

const selectRegion = (event: Event) => {
  filters.value.region = valueOf(event) as WatchRegion
  filters.value.providers = filters.value.providers.filter((id) => providers.value.includes(id))
}
</script>

<template>
  <sp-popover class="fixed inset-y-[1em] right-[1em] w-96 max-w-[calc(100%-2em)]">
    <sp-dialog dismissable class="size-full max-h-full">
      <span slot="heading">Filters</span>
      <div class="flex flex-col gap-5">
        <div class="flex items-center justify-between">
          <p class="text-sm text-(--spectrum-gray-600)">
            {{ activeCount }} active {{ activeCount === 1 ? 'filter' : 'filters' }}
          </p>
          <sp-action-button v-if="activeCount" quiet @click="emit('clear')">
            Clear all
          </sp-action-button>
        </div>

        <fieldset>
          <legend class="mb-1 font-bold">{{ config.dateLabel }}</legend>
          <div class="grid grid-cols-2 gap-2">
            <div v-for="date in dates" :key="date.key" class="flex flex-col">
              <sp-field-label :for="`${id}-${date.key}`">{{ date.label }}</sp-field-label>
              <sp-textfield
                :id="`${id}-${date.key}`"
                :label="`${config.dateLabel} ${date.label}`"
                placeholder="YYYY-MM-DD"
                class="w-full"
                :value="filters[date.key]"
                :invalid="filters[date.key] !== '' && !isDate(filters[date.key])"
                @input="(event: Event) => (filters[date.key] = valueOf(event))"
              />
            </div>
          </div>
        </fieldset>

        <MultiSelect v-model="filters.genres" label="Genres" :options="genreOptions" />
        <MultiSelect
          v-if="statuses.length"
          v-model="filters.status"
          label="Status"
          :options="statuses"
        />
        <MultiSelect v-model="filters.keywords" label="Keywords" :options="keywordOptions" />
        <MultiSelect
          v-model="filters.excludeKeywords"
          label="Exclude Keywords"
          :options="keywordOptions"
        />

        <div class="flex flex-col gap-1">
          <sp-field-label :for="`${id}-language`">Original Language</sp-field-label>
          <sp-picker
            :id="`${id}-language`"
            label="Original Language"
            class="w-full"
            :value="filters.language"
            @change="(event: Event) => (filters.language = valueOf(event) as TvLanguage | 'all')"
          >
            <sp-menu-item value="all">All Languages</sp-menu-item>
            <sp-menu-item
              v-for="language in languages"
              :key="language.value"
              :value="language.value"
            >
              {{ language.label }}
            </sp-menu-item>
          </sp-picker>
        </div>

        <div v-if="config.hasRatings">
          <h3 class="mb-2 font-bold">Content Rating</h3>
          <ToggleGroup v-model="filters.ratings" label="Content Rating" :options="ratings" />
        </div>

        <RangeFilter
          v-model="filters.runtime"
          v-bind="ranges.runtime"
          label="Runtime"
          :caption="`${filters.runtime[0]}-${filters.runtime[1]} minute runtime`"
        />
        <RangeFilter
          v-model="filters.score"
          v-bind="ranges.score"
          label="TMDB User Score"
          :caption="`Ratings between ${filters.score[0]} and ${filters.score[1]}`"
        />
        <RangeFilter
          v-model="filters.votes"
          v-bind="ranges.votes"
          label="TMDB User Vote Count"
          :caption="`Number of votes between ${filters.votes[0]} and ${filters.votes[1]}`"
        />

        <div class="flex flex-col gap-2">
          <h3 class="font-bold">Streaming Services</h3>
          <sp-picker
            label="Streaming region"
            class="w-full"
            :value="filters.region"
            @change="selectRegion"
          >
            <sp-menu-item v-for="region in regions" :key="region.value" :value="region.value">
              {{ region.label }}
            </sp-menu-item>
          </sp-picker>
          <ToggleGroup
            v-model="filters.providers"
            label="Streaming Services"
            :options="providerOptions"
          />
        </div>
      </div>
    </sp-dialog>
  </sp-popover>
</template>
