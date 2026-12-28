<script setup lang="ts">
type Props = {
  id: number
  coverImage?: string
  title: string
  year: string
}

const { coverImage, title, year } = defineProps<Props>()
</script>

<template>
  <li
    tabindex="0"
    class="select-none group relative overflow-hidden rounded-lg transition-transform hover:z-10 hover:scale-105 focus:z-10 focus:scale-105"
  >
    <sp-asset class="aspect-2/3 h-auto w-full overflow-hidden">
      <img
        v-if="coverImage"
        :src="coverImage"
        :alt="title"
        loading="lazy"
        class="size-full object-cover"
      />
      <span v-else class="p-3 text-center text-sm">{{ title }}</span>
    </sp-asset>
    <div
      class="absolute inset-0 flex flex-col justify-end bg-linear-to-t from-black/90 to-black/20 p-3 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus:opacity-100"
    >
      <h2 class="font-bold">{{ title }}</h2>
      <p class="text-sm">{{ year }}</p>
    </div>
  </li>
</template>
