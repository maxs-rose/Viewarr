<script setup lang="ts">
import { MediaType } from '@/lib/clients/Api'
import MediaBrowser from '@/modules/discover/components/MediaBrowser.vue'
import { tvFilterConfig, useDiscoverTv, useTvStatuses } from '@/modules/discover/media'

const { options: statuses } = useTvStatuses()
</script>

<template>
  <MediaBrowser
    :type="MediaType.Tv"
    noun="TV shows"
    :config="tvFilterConfig"
    :statuses="statuses"
    :discover="useDiscoverTv"
  />
</template>
