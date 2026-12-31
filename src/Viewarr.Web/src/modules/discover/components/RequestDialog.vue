<script setup lang="ts">
import type { MediaType } from '@/lib/clients/Api'
import { useQualityProfiles, useRequestMedia } from '@/modules/discover/media'
import { useConnections } from '@/modules/discover/services'
import { computed, ref } from 'vue'

type Props = {
  type: MediaType
  id: number
  /** Left out to request the whole show. */
  season?: number
}

const { type, id, season } = defineProps<Props>()
const emit = defineEmits<{ close: [] }>()

const { data: connections, isPending: loadingServers, isError: serversFailed } = useConnections()
const servers = computed(
  () => connections.value?.filter((x) => x.$type === 'SonarrServiceConfigurationResponse') ?? [],
)

// The first of each is used until another is picked.
const pickedServer = ref<string>()
const server = computed(() => pickedServer.value ?? servers.value[0]?.name ?? '')

const { data: profiles, isError: profilesFailed } = useQualityProfiles(server)
const pickedProfile = ref<number>()
const profile = computed(() => pickedProfile.value ?? profiles.value?.[0]?.id)

const pickServer = (event: Event) => {
  pickedServer.value = (event.target as HTMLInputElement).value
  pickedProfile.value = undefined
}

const pickProfile = (event: Event) => {
  pickedProfile.value = Number((event.target as HTMLInputElement).value)
}

const { mutate: request, isPending } = useRequestMedia()
const failed = ref(false)

const submit = () => {
  if (isPending.value || !server.value || profile.value === undefined) return

  failed.value = false
  request(
    { type, tmdbId: id, service: server.value, qualityProfile: profile.value, season },
    {
      onSuccess: (status) => {
        if (status === 202) emit('close')
        else failed.value = true
      },
      onError: () => (failed.value = true),
    },
  )
}
</script>

<template>
  <sp-dialog-base open underlay dismissable @close.stop.self="emit('close')">
    <sp-dialog size="s">
      <h2 slot="heading" class="spectrum-Heading spectrum-Heading--sizeS">
        {{ season === undefined ? 'Request show' : `Request season ${season}` }}
      </h2>

      <div class="flex flex-col gap-(--spectrum-spacing-300)">
        <div v-if="loadingServers" class="flex justify-center">
          <sp-progress-circle indeterminate label="Loading your servers" />
        </div>
        <sp-help-text v-else-if="serversFailed" variant="negative" icon role="alert">
          Could not load your connections.
        </sp-help-text>
        <p v-else-if="!servers.length">Connect a Sonarr server in Settings to make requests.</p>
        <template v-else>
          <div class="flex flex-col">
            <sp-field-label for="request-server">Server</sp-field-label>
            <sp-picker id="request-server" label="Server" :value="server" @change="pickServer">
              <sp-menu-item v-for="x in servers" :key="x.id" :value="x.name">
                {{ x.name }}
              </sp-menu-item>
            </sp-picker>
          </div>

          <div class="flex flex-col">
            <sp-field-label for="request-profile">Quality profile</sp-field-label>
            <sp-picker
              id="request-profile"
              label="Quality profile"
              :value="String(profile ?? '')"
              :pending="!profiles && !profilesFailed"
              @change="pickProfile"
            >
              <sp-menu-item v-for="x in profiles" :key="x.id" :value="String(x.id)">
                {{ x.name }}
              </sp-menu-item>
            </sp-picker>
          </div>

          <sp-help-text v-if="profilesFailed" variant="negative" icon role="alert">
            Couldn't get the quality profiles from {{ server }}.
          </sp-help-text>
          <sp-help-text v-if="failed" variant="negative" icon role="alert">
            Couldn't make the request. Try again.
          </sp-help-text>
        </template>
      </div>

      <sp-button slot="button" variant="secondary" treatment="outline" @click="emit('close')">
        Cancel
      </sp-button>
      <sp-button
        slot="button"
        variant="accent"
        :pending="isPending"
        :disabled="profile === undefined"
        @click="submit"
      >
        Request
      </sp-button>
    </sp-dialog>
  </sp-dialog-base>
</template>
