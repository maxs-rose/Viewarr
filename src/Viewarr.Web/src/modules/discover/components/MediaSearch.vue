<script setup lang="ts">
type Props = {
  label: string
}

const { label } = defineProps<Props>()
const query = defineModel<string>({ required: true })

const onInput = (event: Event) => {
  query.value = (event.target as HTMLElementTagNameMap['sp-search']).value
}
</script>

<template>
  <sp-search :label="label" :placeholder="label" :value="query" @input="onInput" @submit.prevent />
</template>
