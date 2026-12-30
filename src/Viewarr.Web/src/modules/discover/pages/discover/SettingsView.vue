<script setup lang="ts">
import ConnectDialog from '@/modules/discover/components/ConnectDialog.vue'
import type { ServiceConfigurationResponse } from '@/lib/clients/Api'
import {
  serviceTypes,
  useConnections,
  useDisconnect,
  type ServiceType,
} from '@/modules/discover/services'
import { ref } from 'vue'

const { data: connections, isPending, isError, refetch } = useConnections()
const {
  mutate: disconnect,
  isPending: isRemoving,
  isError: removeFailed,
  reset: resetRemove,
} = useDisconnect()

const connectionsOf = (type: ServiceType) =>
  connections.value?.filter((connection) => connection.$type === type) ?? []

// What the dialog shows is kept while it closes, so it doesn't empty as it fades out.
const connecting = ref<ServiceType>()
const connectOpen = ref(false)
// Bumped on every opening, to start with a blank form.
const attempt = ref(0)

const openConnect = (type: ServiceType) => {
  attempt.value++
  connecting.value = type
  connectOpen.value = true
}

type Removable = Pick<ServiceConfigurationResponse, '$type' | 'id' | 'name'>

const removing = ref<Removable>()
const removeOpen = ref(false)

const openRemove = (connection: Removable) => {
  resetRemove()
  removing.value = connection
  removeOpen.value = true
}

const remove = () => {
  if (removing.value) disconnect(removing.value.id, { onSuccess: () => (removeOpen.value = false) })
}
</script>

<template>
  <div class="flex max-w-3xl flex-col gap-(--spectrum-spacing-400)">
    <header class="flex flex-col gap-(--spectrum-spacing-100)">
      <h2 class="spectrum-Heading spectrum-Heading--sizeM">Connections</h2>
      <p class="spectrum-Body spectrum-Body--sizeS text-(--spectrum-gray-700)">
        Connect Viewarr to your media services.
      </p>
    </header>

    <div v-if="isPending" class="flex justify-center p-(--spectrum-spacing-400)">
      <sp-progress-circle indeterminate label="Loading your connections" />
    </div>

    <div v-else-if="isError" class="flex items-center gap-(--spectrum-spacing-200)" role="alert">
      <p class="spectrum-Body spectrum-Body--sizeS">Could not load your connections.</p>
      <sp-button size="s" variant="secondary" @click="() => refetch()">Try again</sp-button>
    </div>

    <template v-else>
      <template v-for="(service, type) in serviceTypes" :key="type">
        <sp-divider size="s" />
        <section :aria-label="service.name" class="flex flex-col gap-(--spectrum-spacing-200)">
          <div class="flex items-center justify-between gap-(--spectrum-spacing-300)">
            <div>
              <h3 class="spectrum-Heading spectrum-Heading--sizeS">{{ service.name }}</h3>
              <p class="spectrum-Body spectrum-Body--sizeS text-(--spectrum-gray-700)">
                {{ service.description }}
              </p>
            </div>
            <sp-button variant="secondary" treatment="outline" @click="() => openConnect(type)">
              <sp-icon-add-circle slot="icon" />
              Connect {{ service.name }}
            </sp-button>
          </div>

          <ul v-if="connectionsOf(type).length" class="flex flex-col">
            <li
              v-for="connection in connectionsOf(type)"
              :key="connection.id"
              class="flex items-center gap-(--spectrum-spacing-300) py-(--spectrum-spacing-100)"
            >
              <div class="min-w-0 flex-1">
                <p class="spectrum-Body spectrum-Body--sizeM truncate">{{ connection.name }}</p>
                <p class="spectrum-Body spectrum-Body--sizeXS truncate text-(--spectrum-gray-700)">
                  {{ connection.hostname }}
                </p>
              </div>
              <sp-action-button
                quiet
                :label="`Remove ${connection.name}`"
                @click="() => openRemove(connection)"
              >
                <sp-icon-delete slot="icon" />
              </sp-action-button>
            </li>
          </ul>
          <p v-else class="spectrum-Body spectrum-Body--sizeS text-(--spectrum-gray-600)">
            Not connected.
          </p>
        </section>
      </template>
    </template>

    <sp-overlay type="modal" :open.prop="connectOpen" @sp-closed="() => (connectOpen = false)">
      <ConnectDialog
        v-if="connecting"
        :key="attempt"
        :type="connecting"
        @close="() => (connectOpen = false)"
      />
    </sp-overlay>

    <sp-overlay type="modal" :open.prop="removeOpen" @sp-closed="() => (removeOpen = false)">
      <sp-dialog-base v-if="removing" open underlay>
        <sp-dialog size="s" no-divider>
          <h2 slot="heading" class="spectrum-Heading spectrum-Heading--sizeS">
            Remove {{ removing.name }}?
          </h2>
          <p>
            Viewarr will forget this {{ serviceTypes[removing.$type].name }} server and its API key.
          </p>
          <sp-help-text v-if="removeFailed" variant="negative" icon role="alert">
            Couldn't remove the connection. Try again.
          </sp-help-text>
          <sp-button
            slot="button"
            variant="secondary"
            treatment="outline"
            @click="() => (removeOpen = false)"
          >
            Cancel
          </sp-button>
          <sp-button slot="button" variant="negative" :pending="isRemoving" @click="remove">
            Remove
          </sp-button>
        </sp-dialog>
      </sp-dialog-base>
    </sp-overlay>
  </div>
</template>
