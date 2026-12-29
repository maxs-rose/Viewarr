<script setup lang="ts">
import { MediaType } from '@/lib/clients/Api'
import MediaBrowser from '@/modules/discover/components/MediaBrowser.vue'
import { movieFilterConfig, useDiscoverMovies } from '@/modules/discover/media'
</script>

<template>
  <MediaBrowser
    :type="MediaType.Movie"
    noun="movies"
    :config="movieFilterConfig"
    :discover="useDiscoverMovies"
  />
</template>
