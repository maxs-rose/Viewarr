// Gives Vue templates typed props for every registered Spectrum component.
//
// Each `sp-*.js` import adds its element class to the global HTMLElementTagNameMap, so the
// props are derived from Adobe's own typings and nothing here needs updating per component.
import type { HTMLAttributes } from 'vue'

type SpectrumTag = Extract<keyof HTMLElementTagNameMap, `sp-${string}` | 'overlay-trigger'>

// Internal members of the element classes, which are not component props.
type InternalMember =
  | 'renderOptions'
  | 'renderRoot'
  | 'isUpdatePending'
  | 'hasUpdated'
  | 'updateComplete'
  | 'isLTR'
  | `_${string}`

type PropKey<El, K extends keyof El> = K extends keyof HTMLElement | InternalMember
  ? never
  : NonNullable<El[K]> extends ((...args: never[]) => unknown) | Node | { hostConnected?(): void }
    ? never
    : K

type SpectrumProps<El> = {
  [K in keyof El as PropKey<El, K>]?: El[K]
} & HTMLAttributes & {
    // Spectrum's own events, e.g. `@sp-opened`. Adobe's typings don't list them per component.
    [event: `onSp${string}`]: ((event: CustomEvent) => void) | undefined
  }

type SpectrumComponents = {
  [Tag in SpectrumTag]: new () => { $props: SpectrumProps<HTMLElementTagNameMap[Tag]> }
}

declare module 'vue' {
  // eslint-disable-next-line @typescript-eslint/no-empty-object-type
  export interface GlobalComponents extends SpectrumComponents {}
}
