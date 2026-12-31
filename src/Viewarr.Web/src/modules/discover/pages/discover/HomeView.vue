<script setup lang="ts">
import RequestsSection from '@/modules/discover/components/RequestsSection.vue'
import WatchlistSection from '@/modules/discover/components/WatchlistSection.vue'
</script>

<template>
  <div class="flex flex-col gap-(--spectrum-spacing-500)">
    <WatchlistSection />
    <RequestsSection />
  </div>
</template>
