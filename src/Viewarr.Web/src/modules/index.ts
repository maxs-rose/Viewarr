import type { Component } from 'vue'
import type { RouteRecordRaw } from 'vue-router'

type SpectrumIcon = Extract<keyof HTMLElementTagNameMap, `sp-icon-${string}`>

/** An SVG in the public directory, for icons Spectrum 2 doesn't have. */
type SvgIcon = `/icons/${string}.svg`

type ModuleColor = 'blue' | 'green' | 'magenta' | 'purple' | 'seafoam'

export interface AppModule {
  name: string
  title: string
  path: string
  icon: SpectrumIcon | SvgIcon
  color: ModuleColor
  view: () => Promise<Component>
  children?: RouteRecordRaw[]
}

/** The app's modules, in sidebar order. Each gets a route and a sidebar entry. */
export const modules: [AppModule, ...AppModule[]] = [
  {
    name: 'discover',
    title: 'Discover',
    path: '/discover',
    icon: 'sp-icon-discover',
    color: 'purple',
    view: () => import('@/modules/discover/pages/DiscoverView.vue'),
  },
  {
    name: 'library',
    title: 'Library',
    path: '/library',
    icon: 'sp-icon-movie-camera',
    color: 'magenta',
    view: () => import('@/modules/library/pages/LibraryView.vue'),
  },
  {
    name: 'downloads',
    title: 'Downloads',
    path: '/downloads',
    icon: 'sp-icon-download',
    color: 'blue',
    view: () => import('@/modules/downloads/pages/DownloadsView.vue'),
    children: [
      {
        name: 'downloads-info',
        path: ':id',
        component: () => import('@/modules/downloads/pages/DownloadInfo.vue'),
      },
    ],
  },
  {
    name: 'indexers',
    title: 'Indexers',
    path: '/indexers',
    icon: '/icons/globe-search.svg',
    color: 'seafoam',
    view: () => import('@/modules/indexers/pages/IndexersView.vue'),
  },
]
