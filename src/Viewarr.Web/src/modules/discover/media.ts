import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'

export interface MediaItem {
  id: number
  title: string
  date: string
  genres: string[]
  status: string
  keywords: string[]
  language: string
  rating: string
  runtime: number
  score: number
  votes: number
  providers: Record<string, string[]>
}

export interface FilterConfig {
  dateLabel: string
  genres: string[]
  statuses: string[]
  ratings: string[]
}

export const tvFilterConfig: FilterConfig = {
  dateLabel: 'First Air Date',
  genres: [
    'Action & Adventure',
    'Animation',
    'Comedy',
    'Crime',
    'Documentary',
    'Drama',
    'Family',
    'Kids',
    'Mystery',
    'News',
    'Reality',
    'Sci-Fi & Fantasy',
    'Soap',
    'Talk',
    'War & Politics',
    'Western',
  ],
  statuses: ['Returning Series', 'Planned', 'In Production', 'Ended', 'Canceled', 'Pilot'],
  ratings: ['NR', 'TV-Y', 'TV-Y7', 'TV-G', 'TV-PG', 'TV-14', 'TV-MA'],
}

export const languages = [
  { value: 'en', label: 'English' },
  { value: 'es', label: 'Spanish' },
  { value: 'fr', label: 'French' },
  { value: 'de', label: 'German' },
  { value: 'ja', label: 'Japanese' },
  { value: 'ko', label: 'Korean' },
]

export const regions = [
  { value: 'US', label: 'United States' },
  { value: 'CA', label: 'Canada' },
  { value: 'GB', label: 'United Kingdom' },
  { value: 'AU', label: 'Australia' },
]

const worldwide = ['Netflix', 'Prime Video', 'Apple TV', 'Disney+', 'Crunchyroll']

/** The streaming services offered in each region. */
export const providersByRegion: Record<string, string[]> = {
  US: [...worldwide, 'Hulu', 'HBO Max', 'Fubo TV'],
  CA: [...worldwide, 'Fubo TV'],
  GB: [...worldwide, 'HBO Max'],
  AU: [...worldwide, 'HBO Max'],
}

export const ranges = {
  runtime: { min: 0, max: 400, step: 10 },
  score: { min: 1, max: 10, step: 0.5 },
  votes: { min: 0, max: 1000, step: 10 },
}

type Range = [number, number]

const fullRange = ({ min, max }: { min: number; max: number }): Range => [min, max]

const defaultFilters = () => ({
  from: '',
  to: '',
  genres: [] as string[],
  status: [] as string[],
  keywords: [] as string[],
  excludeKeywords: [] as string[],
  language: 'all',
  ratings: [] as string[],
  runtime: fullRange(ranges.runtime),
  score: fullRange(ranges.score),
  votes: fullRange(ranges.votes),
  region: 'US',
  providers: [] as string[],
})

export type Filters = ReturnType<typeof defaultFilters>

export const isDate = (value: string) => {
  const time = Date.parse(value)
  return (
    value.length === 10 && !Number.isNaN(time) && new Date(time).toISOString().startsWith(value)
  )
}

export const sortOptions = [
  { value: 'title-asc', label: 'Title A–Z' },
  { value: 'title-desc', label: 'Title Z–A' },
  { value: 'date-desc', label: 'Newest first' },
  { value: 'date-asc', label: 'Oldest first' },
] as const

export type Sort = (typeof sortOptions)[number]['value']

const compare: Record<Sort, (a: MediaItem, b: MediaItem) => number> = {
  'title-asc': (a, b) => a.title.localeCompare(b.title),
  'title-desc': (a, b) => b.title.localeCompare(a.title),
  'date-desc': (a, b) => b.date.localeCompare(a.date),
  'date-asc': (a, b) => a.date.localeCompare(b.date),
}

const anyOf = (selected: string[], values: string[]) =>
  selected.length === 0 || selected.some((value) => values.includes(value))

const within = (value: number, [min, max]: Range) => value >= min && value <= max

const matches = (item: MediaItem, filters: Filters) =>
  (!isDate(filters.from) || item.date >= filters.from) &&
  (!isDate(filters.to) || item.date <= filters.to) &&
  anyOf(filters.genres, item.genres) &&
  anyOf(filters.status, [item.status]) &&
  anyOf(filters.keywords, item.keywords) &&
  !filters.excludeKeywords.some((keyword) => item.keywords.includes(keyword)) &&
  (filters.language === 'all' || item.language === filters.language) &&
  anyOf(filters.ratings, [item.rating]) &&
  within(item.runtime, filters.runtime) &&
  within(item.score, filters.score) &&
  item.votes >= filters.votes[0] &&
  (filters.votes[1] === ranges.votes.max || item.votes <= filters.votes[1]) &&
  anyOf(filters.providers, item.providers[filters.region] ?? [])

const isFullRange = (value: Range, { min, max }: { min: number; max: number }) =>
  value[0] === min && value[1] === max

const activeFiltersOf = (filters: Filters) => {
  const list = (values: string[]) => values.join(', ')
  const range = ([min, max]: Range) => `${min}–${max}`
  const language = languages.find(({ value }) => value === filters.language)?.label
  const off = defaultFilters()

  const all: [active: boolean, label: string, reset: Partial<Filters>][] = [
    [
      isDate(filters.from) || isDate(filters.to),
      `Dates: ${filters.from || 'any'} to ${filters.to || 'any'}`,
      { from: off.from, to: off.to },
    ],
    [filters.genres.length > 0, `Genres: ${list(filters.genres)}`, { genres: off.genres }],
    [filters.status.length > 0, `Status: ${list(filters.status)}`, { status: off.status }],
    [
      filters.keywords.length > 0,
      `Keywords: ${list(filters.keywords)}`,
      { keywords: off.keywords },
    ],
    [
      filters.excludeKeywords.length > 0,
      `Excluding: ${list(filters.excludeKeywords)}`,
      { excludeKeywords: off.excludeKeywords },
    ],
    [filters.language !== 'all', `Language: ${language}`, { language: off.language }],
    [filters.ratings.length > 0, `Rating: ${list(filters.ratings)}`, { ratings: off.ratings }],
    [
      !isFullRange(filters.runtime, ranges.runtime),
      `Runtime: ${range(filters.runtime)} min`,
      { runtime: off.runtime },
    ],
    [
      !isFullRange(filters.score, ranges.score),
      `Score: ${range(filters.score)}`,
      { score: off.score },
    ],
    [
      !isFullRange(filters.votes, ranges.votes),
      `Votes: ${range(filters.votes)}`,
      { votes: off.votes },
    ],
    [
      filters.providers.length > 0,
      `Streaming: ${list(filters.providers)}`,
      { providers: off.providers },
    ],
  ]
  return all.filter(([active]) => active).map(([, label, reset]) => ({ label, reset }))
}

export function useMediaFilter<T extends MediaItem>(items: MaybeRefOrGetter<T[]>) {
  const query = ref('')
  const filters = ref(defaultFilters())
  const sort = ref<Sort>('title-asc')

  const keywords = computed(() =>
    [...new Set(toValue(items).flatMap((item) => item.keywords))].sort(),
  )

  const results = computed(() => {
    const search = query.value.trim().toLocaleLowerCase()
    return toValue(items)
      .filter((item) => item.title.toLocaleLowerCase().includes(search))
      .filter((item) => matches(item, filters.value))
      .sort(compare[sort.value])
  })

  const activeFilters = computed(() => activeFiltersOf(filters.value))

  const clear = () => {
    query.value = ''
    filters.value = defaultFilters()
  }

  return { query, filters, sort, keywords, results, activeFilters, clear }
}
