<script setup lang="ts">
import { onMounted, onUnmounted, useTemplateRef } from 'vue'

type Props = {
  triggerPoint?: string
}

type Emit = {
  reach: []
}

const props = withDefaults(defineProps<Props>(), { triggerPoint: '600px' })
const emit = defineEmits<Emit>()
const trigger = useTemplateRef('trigger')
let observer: IntersectionObserver | undefined

onMounted(() => {
  const element = trigger.value!
  observer = new IntersectionObserver(
    ([entry]) => {
      if (!entry?.isIntersecting) return
      observer?.disconnect()
      emit('reach')
    },
    { root: element.closest('main'), rootMargin: `0px 0px ${props.triggerPoint} 0px` },
  )
  observer.observe(element)
})

onUnmounted(() => observer?.disconnect())
</script>

<template>
  <div ref="trigger" class="h-px" />
</template>
