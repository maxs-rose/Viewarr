import {
  DiscoverSort,
  MediaType,
  TvLanguage,
  TvRating,
  TvStatus,
  WatchRegion,
  type Genre,
  type GetMovieEndpointParams,
  type GetTvEndpointParams,
  type MediaDetails,
  type MediaRequest,
  type Pagination,
  type WatchlistItem,
} from '@/lib/clients/Api'
import { useApi } from '@/lib/useApi'
import {
  keepPreviousData,
  useInfiniteQuery,
  useMutation,
  useQuery,
  useQueryClient,
  type QueryClient,
  useMutationState,
} from '@tanstack/vue-query'
import {
  computed,
  onScopeDispose,
  ref,
  shallowRef,
  toValue,
  watch,
  type MaybeRefOrGetter,
  type Ref,
} from 'vue'

export interface Option<T> {
  value: T
  label: string
}

export interface FilterConfig {
  dateLabel: string
  /** The content ratings offered are TV's, so movies go without. */
  hasRatings: boolean
}

export const tvFilterConfig: FilterConfig = {
  dateLabel: 'First Air Date',
  hasRatings: true,
}

export const movieFilterConfig: FilterConfig = {
  dateLabel: 'Release Date',
  hasRatings: false,
}

/** TMDB's watch provider ids. Prime Video has a different one depending on the region. */
export const StreamingService = {
  Netflix: 8,
  PrimeVideo: 9,
  PrimeVideoInternational: 119,
  AppleTv: 350,
  DisneyPlus: 337,
  Crunchyroll: 283,
  Hulu: 15,
  HboMax: 1899,
  FuboTv: 257,
} as const

const { Netflix, PrimeVideo, PrimeVideoInternational, AppleTv, DisneyPlus, Crunchyroll } =
  StreamingService
const { Hulu, HboMax, FuboTv } = StreamingService

const worldwide = [Netflix, AppleTv, DisneyPlus, Crunchyroll]

/** The streaming services offered in each region. */
export const providersByRegion: Record<WatchRegion, number[]> = {
  US: [...worldwide, PrimeVideo, Hulu, HboMax, FuboTv],
  CA: [...worldwide, PrimeVideoInternational, FuboTv],
  GB: [...worldwide, PrimeVideo, HboMax],
  AU: [...worldwide, PrimeVideoInternational, HboMax],
}

// There is no endpoint that lists keywords yet, so these are the ones offered.
export const keywords = [
  'anime',
  'based on novel or book',
  'heist',
  'small town',
  'superhero',
  'time travel',
]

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
  genres: [] as number[],
  status: [] as TvStatus[],
  keywords: [] as string[],
  excludeKeywords: [] as string[],
  language: TvLanguage.En as TvLanguage | 'all',
  ratings: [] as TvRating[],
  runtime: fullRange(ranges.runtime),
  score: fullRange(ranges.score),
  votes: fullRange(ranges.votes),
  region: WatchRegion.US as WatchRegion,
  providers: [] as number[],
})

export type Filters = ReturnType<typeof defaultFilters>

export const isDate = (value: string) => {
  const time = Date.parse(value)
  return (
    value.length === 10 && !Number.isNaN(time) && new Date(time).toISOString().startsWith(value)
  )
}

const isFullRange = (value: Range, { min, max }: { min: number; max: number }) =>
  value[0] === min && value[1] === max

const activeFiltersOf = (filters: Filters, genres: Genre[], statuses: Option<TvStatus>[]) => {
  const list = (values: string[]) => values.join(', ')
  const genreName = (id: number) => genres.find((genre) => genre.id === id)?.name ?? String(id)
  const range = ([min, max]: Range) => `${min}–${max}`
  const statusName = (status: TvStatus) =>
    statuses.find(({ value }) => value === status)?.label ?? status
  const { values: languageNames } = useTvLanguages()
  const { values: ratingNames } = useTvRatings()
  const { values: serviceNames } = useStreamingServices()
  const language = filters.language === 'all' ? 'All' : languageNames[filters.language]
  const off = defaultFilters()

  const all: [active: boolean, label: string, reset: Partial<Filters>][] = [
    [
      isDate(filters.from) || isDate(filters.to),
      `Dates: ${filters.from || 'any'} to ${filters.to || 'any'}`,
      { from: off.from, to: off.to },
    ],
    [
      filters.genres.length > 0,
      `Genres: ${list(filters.genres.map(genreName))}`,
      { genres: off.genres },
    ],
    [
      filters.status.length > 0,
      `Status: ${list(filters.status.map(statusName))}`,
      { status: off.status },
    ],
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
    [filters.language !== off.language, `Language: ${language}`, { language: off.language }],
    [
      filters.ratings.length > 0,
      `Rating: ${list(filters.ratings.map((rating) => ratingNames[rating]))}`,
      { ratings: off.ratings },
    ],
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
      `Streaming: ${list(filters.providers.map((id) => serviceNames[id] ?? String(id)))}`,
      { providers: off.providers },
    ],
  ]
  return all.filter(([active]) => active).map(([, label, reset]) => ({ label, reset }))
}

export function useMediaFilter(
  genres: MaybeRefOrGetter<Genre[]>,
  statuses: MaybeRefOrGetter<Option<TvStatus>[]>,
) {
  const query = ref('')
  const filters = ref(defaultFilters())
  const sort = ref<DiscoverSort>(DiscoverSort.Popularity)

  const activeFilters = computed(() =>
    activeFiltersOf(filters.value, toValue(genres), toValue(statuses)),
  )

  const clear = () => {
    query.value = ''
    filters.value = defaultFilters()
  }

  return { query, filters, sort, activeFilters, clear }
}

// A filter that is off is left undefined: the client would send null as the text "null".
const movieParams = (
  query: string,
  filters: Filters,
  sort: DiscoverSort,
): Omit<GetMovieEndpointParams, 'page' | 'limit'> => {
  const chosen = <T>(values: T[]) => (values.length ? [...values] : undefined)
  const above = (value: number, min: number) => (value > min ? value : undefined)
  const below = (value: number, max: number) => (value < max ? value : undefined)
  const { runtime, score, votes } = filters

  return {
    query: query.trim() || undefined,
    sort,
    from: isDate(filters.from) ? filters.from : undefined,
    to: isDate(filters.to) ? filters.to : undefined,
    genres: chosen(filters.genres),
    keywords: chosen(filters.keywords),
    excludeKeywords: chosen(filters.excludeKeywords),
    // Leaving the language out means English to the API, so all languages is sent as empty.
    language: filters.language === 'all' ? ('' as TvLanguage) : filters.language,
    runtimeMin: above(runtime[0], ranges.runtime.min),
    runtimeMax: below(runtime[1], ranges.runtime.max),
    scoreMin: above(score[0], ranges.score.min),
    scoreMax: below(score[1], ranges.score.max),
    votesMin: above(votes[0], ranges.votes.min),
    votesMax: below(votes[1], ranges.votes.max),
    region: filters.region,
    providers: chosen(filters.providers),
  }
}

const tvParams = (
  query: string,
  filters: Filters,
  sort: DiscoverSort,
): Omit<GetTvEndpointParams, 'page' | 'limit'> => ({
  ...movieParams(query, filters, sort),
  status: filters.status.length ? [...filters.status] : undefined,
  ratings: filters.ratings.length ? [...filters.ratings] : undefined,
})

// TMDB serves no pages past this one.
const lastTmdbPage = 500

/** What the grid shows of a movie or TV show. */
export interface MediaItem {
  id: number
  title: string
  year: string
  posterPath?: string | null
}

export interface MediaPage {
  data: MediaItem[]
  pagination: Pagination
}

const toItem = (id: number, title: string, date?: string | null, posterPath?: string | null) => ({
  id,
  title,
  year: date?.slice(0, 4) ?? '',
  posterPath,
})

const useDiscover = <P extends object>(
  key: string,
  toParams: (query: string, filters: Filters, sort: DiscoverSort) => P,
  fetchPage: (
    params: P & { page: number; limit: number },
    signal: AbortSignal,
  ) => Promise<MediaPage>,
  query: Ref<string>,
  filters: Ref<Filters>,
  sort: Ref<DiscoverSort>,
) => {
  const current = computed(() => toParams(query.value, filters.value, sort.value))
  const params = shallowRef(current.value)

  // Typing and dragging a slider change these many times, so wait for them to settle.
  let timer: ReturnType<typeof setTimeout> | undefined
  watch(current, (value) => {
    clearTimeout(timer)
    timer = setTimeout(() => (params.value = value), 300)
  })
  onScopeDispose(() => clearTimeout(timer))

  return useInfiniteQuery({
    // The key is typed loosely: Vue Query can't unwrap the type of a generic ref.
    queryKey: ['discovery', key, params as Ref<object>] as const,
    initialPageParam: 1,
    placeholderData: keepPreviousData,
    queryFn: ({ pageParam, signal }) =>
      fetchPage({ ...params.value, page: pageParam, limit: 20 }, signal),
    getNextPageParam: ({ pagination: { page, lastPage } }) =>
      page < Math.min(lastPage, lastTmdbPage) ? page + 1 : undefined,
  })
}

export const useDiscoverTv = (query: Ref<string>, filters: Ref<Filters>, sort: Ref<DiscoverSort>) =>
  useDiscover(
    'tv',
    tvParams,
    async (params, signal) => {
      const res = await useApi().discovery.getTvEndpoint(params, { signal })

      if (!res.ok) throw new Error('Failed to fetch TV shows')

      const { data, pagination } = res.data
      return {
        data: data.map((x) => toItem(x.id, x.name, x.firstAirDate, x.posterPath)),
        pagination,
      }
    },
    query,
    filters,
    sort,
  )

export const useDiscoverMovies = (
  query: Ref<string>,
  filters: Ref<Filters>,
  sort: Ref<DiscoverSort>,
) =>
  useDiscover(
    'movies',
    movieParams,
    async (params, signal) => {
      const res = await useApi().discovery.getMovieEndpoint(params, { signal })

      if (!res.ok) throw new Error('Failed to fetch movies')

      const { data, pagination } = res.data
      return {
        data: data.map((x) => toItem(x.id, x.title, x.releaseDate, x.posterPath)),
        pagination,
      }
    },
    query,
    filters,
    sort,
  )

const mediaQuery = (type: MediaType, id: number) => ({
  queryKey: ['media', type, 'details', id] as const,
  queryFn: async ({ signal }: { signal: AbortSignal }) => {
    const res = await useApi().discovery.getDetailsEndpoint({ type, id }, { signal })

    if (!res.ok) throw new Error('Failed to get details')

    return res.data
  },
  staleTime: Infinity,
})

export const useMedia = (type: MediaType, id: number, enabled: MaybeRefOrGetter<boolean>) =>
  useQuery({ ...mediaQuery(type, id), enabled })

const toTypedItems = (list: WatchlistItem[]) =>
  list.map(({ type, id, title, releaseDate, posterPath }) => ({
    type,
    ...toItem(id, title, releaseDate, posterPath),
  }))

export const useWatchlistItems = () => {
  const { data, isPending, isError, refetch } = useWatchlist()

  const items = computed(() => toTypedItems(data.value ?? []))

  return { items, isPending, isError, refetch }
}

export const useRequestItems = () => {
  const { data, isPending, isError, refetch } = useRequests()

  // A show requested on several servers is listed once for each.
  const items = computed(() => {
    const unique = new Map((data.value ?? []).map((x) => [`${x.type}-${x.id}`, x]))
    return toTypedItems([...unique.values()])
  })

  return { items, isPending, isError, refetch }
}

export const useSeason = (id: number, season: number) =>
  useQuery({
    queryKey: ['media', MediaType.Tv, 'details', id, 'season', season] as const,
    staleTime: Infinity,
    queryFn: async ({ signal }) => {
      const res = await useApi().discovery.getSeasonEndpoint({ id, season }, { signal })

      if (!res.ok) throw new Error('Failed to get season')

      return res.data
    },
  })

export const useGenres = (type: MediaType) =>
  useQuery({
    queryKey: ['discovery', 'genres', type] as const,
    staleTime: Infinity,
    queryFn: async ({ queryKey, signal }) => {
      const api = useApi()
      const [, , type] = queryKey

      const res = await api.discovery.getGenresEndpoint({ type }, { signal })

      if (!res.ok) throw new Error('Failed to fetch genres')

      return res.data
    },
  })

const listOf = { inWatchlist: 'watchlist', requested: 'requests' } as const

/** Fetches the lists that have changed since they were loaded. */
export const useRefreshLists = () => {
  const client = useQueryClient()

  return () =>
    Object.values(listOf).forEach((list) =>
      client.refetchQueries({ queryKey: [list], predicate: (query) => query.state.isInvalidated }),
    )
}

/** Marks the cached details, so the buttons change without fetching them again. */
const setFlag = (
  client: QueryClient,
  flag: keyof typeof listOf,
  type: MediaType,
  id: number,
  value: boolean,
  season?: number,
) => {
  // Only marked for now, so a card doesn't vanish from under its open overview.
  client.invalidateQueries({ queryKey: [listOf[flag]], refetchType: 'none' })

  client.setQueryData<MediaDetails>(['media', type, 'details', id], (data) => {
    if (!data) return data
    if (data.type !== 'MediaDetailsTv') return { ...data, [flag]: value }

    const seasons = data.seasons.map((x) =>
      season === undefined || x.seasonNumber === season ? { ...x, [flag]: value } : x,
    )

    const wholeShow = season === undefined ? value : seasons.every((x) => x[flag])

    return { ...data, seasons, [flag]: wholeShow }
  })
}

export const useWatchlist = () =>
  useQuery({
    queryKey: ['watchlist'],
    // Not while the page is open, so a card doesn't vanish from under its open overview.
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
    queryFn: async ({ signal }) => {
      const api = useApi()
      const res = await api.discovery.getWatchlistEndpoint({ signal })

      if (!res.ok) throw new Error('Failed to fetch watchlist')

      return res.data
    },
  })

export const useAddToWatchlist = () =>
  useMutation<number, void, { type: MediaType; id: number; season?: number }>({
    mutationKey: ['watchlist', 'add'],
    mutationFn: async ({ type, id, season }) => {
      const api = useApi()

      const res = await api.discovery.watchlistAddEndpoint({ id, type, season: season ?? null })

      return res.status
    },
    onSuccess: (status, { type, id, season }, _, { client }) => {
      if (status !== 202) return

      setFlag(client, 'inWatchlist', type, id, true, season)
    },
  })

export const useRemoveFromWatchlist = () =>
  useMutation<number, void, { type: MediaType; id: number; season?: number }>({
    mutationKey: ['watchlist', 'remove'],
    mutationFn: async ({ type, id, season }) => {
      const api = useApi()

      const res = await api.discovery.watchlistRemoveEndpoint({
        id,
        type,
        season: season ?? undefined,
      })

      return res.status
    },
    onSuccess: (status, { type, id, season }, _, { client }) => {
      if (status !== 202) return

      setFlag(client, 'inWatchlist', type, id, false, season)
    },
  })

/** Tells whether a watchlist add or remove is still in flight, for the whole show or one season. */
export const useWatchlistPending = () => {
  const pending = useMutationState({
    filters: { mutationKey: ['watchlist'], status: 'pending' },
    select: (mutation) => mutation.state.variables as { type: MediaType; id: number; season?: number },
  })

  return (type: MediaType, id: number, season?: number) =>
    pending.value.some((x) => x.type === type && x.id === id && x.season === season)
}

export const useRequests = () =>
  useQuery({
    queryKey: ['requests'],
    // As with the watchlist, so a card doesn't vanish from under its open overview.
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
    queryFn: async ({ signal }) => {
      const res = await useApi().discovery.getMediaRequestsEndpoint({ signal })

      if (!res.ok) throw new Error('Failed to fetch requests')

      return res.data
    },
  })

export const useQualityProfiles = (server: MaybeRefOrGetter<string>) =>
  useQuery({
    queryKey: ['discovery', 'profiles', computed(() => toValue(server))] as const,
    enabled: () => !!toValue(server),
    queryFn: async ({ signal }) => {
      const res = await useApi().discovery.sonarrProfilesEndpoint(
        { server: toValue(server) },
        { signal },
      )

      if (!res.ok) throw new Error('Failed to fetch quality profiles')

      return res.data
    },
  })

export const useRequestMedia = () =>
  useMutation({
    mutationKey: ['requests', 'add'],
    mutationFn: async (request: MediaRequest) => {
      const res = await useApi().discovery.makeMediaRequestEndpoint(request)

      return res.status
    },
    onSuccess: (status, { type, tmdbId, season }, _, { client }) => {
      if (status !== 202) return

      setFlag(client, 'requested', type, tmdbId, true, season ?? undefined)
    },
  })

export const useRemoveRequest = () =>
  useMutation({
    mutationKey: ['requests', 'remove'],
    mutationFn: async ({ type, id, season }: { type: MediaType; id: number; season?: number }) => {
      const api = useApi()
      const services = await api.discovery.listServicesEndpoint()

      if (!services.ok) throw new Error('Failed to fetch connections')

      // The details don't say which server a request is on, so it is removed from all of them.
      const results = await Promise.all(
        services.data
          .filter((service) => service.$type === 'SonarrServiceConfigurationResponse')
          .map(({ name }) =>
            api.discovery.removeMediaRequestEndpoint({ type, tmdbId: id, service: name, season }),
          ),
      )

      // A server without the request answers 404.
      return results.some((res) => res.ok)
    },
    onSuccess: (removed, { type, id, season }, _, { client }) => {
      if (!removed) return

      setFlag(client, 'requested', type, id, false, season)
    },
  })

const lookup = <T extends string>(values: Record<T, string>) => ({
  values,
  options: Object.entries<string>(values).map(([value, label]) => ({ value: value as T, label })),
})

export const useTvStatuses = () =>
  lookup<TvStatus>({
    [TvStatus.ReturningSeries]: 'Returning Series',
    [TvStatus.Planned]: 'Planned',
    [TvStatus.InProduction]: 'In Production',
    [TvStatus.Ended]: 'Ended',
    [TvStatus.Canceled]: 'Canceled',
    [TvStatus.Pilot]: 'Pilot',
  })

export const useTvRatings = () =>
  lookup<TvRating>({
    [TvRating.NR]: 'NR',
    [TvRating.TVY]: 'TV-Y',
    [TvRating.TVY7]: 'TV-Y7',
    [TvRating.TVG]: 'TV-G',
    [TvRating.TVPG]: 'TV-PG',
    [TvRating.TV14]: 'TV-14',
    [TvRating.TVMA]: 'TV-MA',
  })

export const useTvLanguages = () =>
  lookup<TvLanguage>({
    [TvLanguage.En]: 'English',
    [TvLanguage.Es]: 'Spanish',
    [TvLanguage.Fr]: 'French',
    [TvLanguage.De]: 'German',
    [TvLanguage.Ja]: 'Japanese',
    [TvLanguage.Ko]: 'Korean',
  })

export const useWatchRegions = () =>
  lookup<WatchRegion>({
    [WatchRegion.US]: 'United States',
    [WatchRegion.CA]: 'Canada',
    [WatchRegion.GB]: 'United Kingdom',
    [WatchRegion.AU]: 'Australia',
  })

export const useStreamingServices = () => {
  const values: Record<number, string> = {
    [StreamingService.Netflix]: 'Netflix',
    [StreamingService.PrimeVideo]: 'Prime Video',
    [StreamingService.PrimeVideoInternational]: 'Prime Video',
    [StreamingService.AppleTv]: 'Apple TV',
    [StreamingService.DisneyPlus]: 'Disney+',
    [StreamingService.Crunchyroll]: 'Crunchyroll',
    [StreamingService.Hulu]: 'Hulu',
    [StreamingService.HboMax]: 'HBO Max',
    [StreamingService.FuboTv]: 'Fubo TV',
  }

  return {
    values,
    options: Object.entries(values).map(([id, label]) => ({ value: Number(id), label })),
  }
}

export const useDiscoverSorts = () =>
  lookup<DiscoverSort>({
    [DiscoverSort.Popularity]: 'Most popular',
    [DiscoverSort.TitleAsc]: 'Title A–Z',
    [DiscoverSort.TitleDesc]: 'Title Z–A',
    [DiscoverSort.DateDesc]: 'Newest first',
    [DiscoverSort.DateAsc]: 'Oldest first',
  })

const posterBase = 'https://image.tmdb.org/t/p/w300_and_h450_face/'
export const posterUrl = (path?: string | null) =>
  path ? posterBase + path.replace(/^\//, '') : undefined

const stillBase = 'https://image.tmdb.org/t/p/w300/'
export const stillUrl = (path?: string | null) =>
  path ? stillBase + path.replace(/^\//, '') : undefined

const heroBase = 'https://image.tmdb.org/t/p/w1920_and_h800_multi_faces/'
export const heroUrl = (path?: string | null) =>
  path ? heroBase + path.replace(/^\//, '') : undefined
