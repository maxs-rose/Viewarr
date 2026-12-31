<script lang="ts" setup>
import GridContent from '@/modules/discover/components/GridContent.vue'
import {useRefreshLists, useWatchlistItems} from '@/modules/discover/media'
import {computed} from 'vue'

const {items, isPending, isError, refetch} = useWatchlistItems()

const columns = computed(() => Math.ceil(items.value.length / 2))

const refreshLists = useRefreshLists()
</script>

<template>
  <section class="flex flex-col gap-(--spectrum-spacing-300)">
    <h2 class="spectrum-Heading spectrum-Heading--sizeM">Watchlist</h2>

    <div v-if="items.length" class="overflow-x-auto">
      <ul
          :style="{ '--columns': columns }"
          class="grid w-[max(100%,calc(var(--columns)*10.375rem+0.5rem))] grid-cols-[repeat(auto-fill,9.375rem)] gap-4 p-3"
      >
        <GridContent
            v-for="item in items"
            :id="item.id"
            :key="`${item.type}-${item.id}`"
            :poster-image="item.posterPath"
            :title="item.title"
            :type="item.type"
            :year="item.year"
            @closed="refreshLists"
        />
      </ul>
    </div>

    <sp-illustrated-message v-else-if="!isPending && !isError">
      <h2 slot="heading">Your watchlist is empty</h2>
      <span slot="description">Add movies and TV shows to see them here.</span>
    </sp-illustrated-message>

    <div v-if="isPending" class="flex justify-center p-(--spectrum-spacing-400)">
      <sp-progress-circle indeterminate label="Loading your watchlist"/>
    </div>

    <div v-else-if="isError" class="flex items-center gap-(--spectrum-spacing-200)" role="alert">
      <p class="spectrum-Body spectrum-Body--sizeS">Could not load your watchlist.</p>
      <sp-button size="s" variant="secondary" @click="() => refetch()">Try again</sp-button>
    </div>
  </section>
</template>
