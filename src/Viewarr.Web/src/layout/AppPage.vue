<script setup lang="ts">
type Props = {
  title?: string
}

type Slots = {
  default: unknown
  header?: unknown
  sidebar?: unknown
  /** Docked below the main content, with its own scrolling. */
  panel?: unknown
  footer?: unknown
}

const { title } = defineProps<Props>()
defineSlots<Slots>()
</script>

<template>
  <div class="flex min-h-0 flex-1 flex-col">
    <header
      v-if="title || $slots.header"
      class="flex items-center gap-3 border-b border-(--spectrum-gray-300) bg-(--spectrum-gray-50) p-3"
    >
      <h1 v-if="title" class="text-2xl font-bold">{{ title }}</h1>
      <slot name="header" />
    </header>
    <div class="flex min-h-0 flex-1">
      <aside
        v-if="$slots.sidebar"
        class="w-64 shrink-0 overflow-y-auto border-r bg-(--spectrum-gray-50) border-(--spectrum-gray-300) p-3"
      >
        <slot name="sidebar" />
      </aside>
      <sp-split-view
        vertical
        resizable
        primary-size="55%"
        :primary-min="120"
        :secondary-min="120"
        label="Resize the panel"
        class="min-w-0 flex-1 [--mod-splitview-background-color:transparent]"
      >
        <!-- The split view keeps the dragged height, so undo it while there is no panel. -->
        <main
          class="overflow-y-auto p-6"
          :class="$slots.panel ? 'max-h-[calc(100%-120px)]' : 'h-full'"
        >
          <slot />
        </main>
        <section v-if="$slots.panel" class="min-h-0 bg-(--spectrum-gray-50)">
          <slot name="panel" />
        </section>
      </sp-split-view>
    </div>
    <footer
      v-if="$slots.footer"
      class="flex justify-end gap-2 border-t border-(--spectrum-gray-300) bg-(--spectrum-gray-50) px-3 py-2"
    >
      <slot name="footer" />
    </footer>
  </div>
</template>
