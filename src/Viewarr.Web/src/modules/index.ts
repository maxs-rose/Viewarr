import type { Component } from 'vue'

type SpectrumIcon = Extract<keyof HTMLElementTagNameMap, `sp-icon-${string}`>

export interface AppModule {
  /** Route name, unique per module. */
  name: string
  /** Shown as the sidebar tooltip and read by screen readers. */
  title: string
  path: string
  /** Icon tag; register it in spectrum-components.ts first. */
  icon: SpectrumIcon
  /** Any CSS color. Give each module its own. */
  color: string
  view: () => Promise<Component>
}

/** The app's modules, in sidebar order. Each gets a route and a sidebar entry. */
export const modules: [AppModule, ...AppModule[]] = [
  {
    name: 'downloads',
    title: 'Downloads',
    path: '/downloads',
    icon: 'sp-icon-download',
    color: 'var(--color-blue-600)',
    view: () => import('./downloads/DownloadsView.vue'),
  },
]
