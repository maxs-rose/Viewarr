<script setup lang="ts">
import { serviceTypes, useConnect, type ServiceType } from '@/modules/discover/services'
import { computed, reactive, ref } from 'vue'

const { type } = defineProps<{ type: ServiceType }>()
const emit = defineEmits<{ close: [] }>()

const { mutate: connect, isPending } = useConnect()

const service = computed(() => serviceTypes[type])

const form = reactive({ name: '', hostname: '', apiKey: '' })
const submitted = ref(false)
const nameTaken = ref<string>()
const failed = ref(false)

const isWebAddress = (value: string) => /^https?:$/.test(URL.parse(value)?.protocol ?? '')

const errors = computed(() => ({
  name: !form.name.trim()
    ? 'Enter a name.'
    : form.name.trim() === nameTaken.value
      ? `A ${service.value.name} server with this name already exists.`
      : undefined,
  hostname: isWebAddress(form.hostname.trim())
    ? undefined
    : 'Enter a URL that starts with http:// or https://.',
  apiKey: form.apiKey.trim() ? undefined : 'Enter an API key.',
}))

// Errors wait for the first attempt, so an untouched form isn't all red.
const error = (field: keyof typeof form) => (submitted.value ? errors.value[field] : undefined)

const update = (field: keyof typeof form, event: Event) => {
  form[field] = (event.target as HTMLInputElement).value
  failed.value = false
}

const submit = () => {
  submitted.value = true
  failed.value = false
  if (isPending.value || Object.values(errors.value).some(Boolean)) return

  const name = form.name.trim()
  const details = { name, hostname: form.hostname.trim(), apiKey: form.apiKey.trim() }
  connect(
    { $type: service.value.request, ...details },
    {
      onSuccess: ({ status }) => {
        if (status === 200) emit('close')
        else if (status === 409) nameTaken.value = name
        else failed.value = true
      },
      onError: () => (failed.value = true),
    },
  )
}
</script>

<template>
  <sp-dialog-base open underlay dismissable @close="emit('close')">
    <sp-dialog size="m">
      <h2 slot="heading" class="spectrum-Heading spectrum-Heading--sizeS">
        Connect {{ service.name }}
      </h2>

      <div class="flex flex-col gap-(--spectrum-spacing-300)">
        <div class="flex flex-col">
          <sp-field-label for="connection-name" required>Name</sp-field-label>
          <sp-textfield
            id="connection-name"
            class="w-full"
            :value="form.name"
            :invalid="!!error('name')"
            @input="(event: Event) => update('name', event)"
            @keydown.enter="submit"
          >
            <sp-help-text v-if="error('name')" slot="negative-help-text">
              {{ error('name') }}
            </sp-help-text>
          </sp-textfield>
        </div>

        <div class="flex flex-col">
          <sp-field-label for="connection-url" required>Server URL</sp-field-label>
          <sp-textfield
            id="connection-url"
            class="w-full"
            type="url"
            :value="form.hostname"
            :invalid="!!error('hostname')"
            @input="(event: Event) => update('hostname', event)"
            @keydown.enter="submit"
          >
            <sp-help-text v-if="error('hostname')" slot="negative-help-text">
              {{ error('hostname') }}
            </sp-help-text>
            <sp-help-text v-else slot="help-text">For example, {{ service.example }}</sp-help-text>
          </sp-textfield>
        </div>

        <div class="flex flex-col">
          <sp-field-label for="connection-key" required>API key</sp-field-label>
          <sp-textfield
            id="connection-key"
            class="w-full"
            type="password"
            autocomplete="off"
            :value="form.apiKey"
            :invalid="!!error('apiKey')"
            @input="(event: Event) => update('apiKey', event)"
            @keydown.enter="submit"
          >
            <sp-help-text v-if="error('apiKey')" slot="negative-help-text">
              {{ error('apiKey') }}
            </sp-help-text>
          </sp-textfield>
        </div>

        <sp-help-text v-if="failed" variant="negative" icon role="alert">
          Couldn't connect to {{ service.name }}. Check the server URL and API key, then try again.
        </sp-help-text>
        <sp-help-text v-else-if="type === 'JellyfinServiceConfigurationResponse'">
          These details are saved without testing the connection.
        </sp-help-text>
      </div>

      <sp-button slot="button" variant="secondary" treatment="outline" @click="emit('close')">
        Cancel
      </sp-button>
      <sp-button slot="button" variant="accent" :pending="isPending" @click="submit">
        Connect
      </sp-button>
    </sp-dialog>
  </sp-dialog-base>
</template>
