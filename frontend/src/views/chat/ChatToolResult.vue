<template>
  <div v-if="parsed" class="mb-2">
    <!-- Multiple results -->
    <template v-if="Array.isArray(parsed)">
      <div v-for="(item, idx) in parsed" :key="idx">
        <ChatToolResultItem :type="item.type" :data="item.data" />
      </div>
    </template>
    <!-- Single result -->
    <template v-else>
      <ChatToolResultItem :type="parsed.type" :data="parsed.data" />
    </template>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import ChatToolResultItem from './ChatToolResultItem.vue'

const props = defineProps<{
  toolResultJson: string
}>()

const parsed = computed(() => {
  try {
    return JSON.parse(props.toolResultJson)
  } catch {
    return null
  }
})
</script>
