<script lang="ts">
export type FileNode = {
  name: string
  /** Set for folders only. */
  children?: FileNode[]
  /** From 0 to 100. Set for files only. */
  progress?: number
}

export type FileEntry = {
  path: string
  progress: number
}

const collator = new Intl.Collator(undefined, { numeric: true })

const sortNodes = (nodes: FileNode[]) => {
  nodes.sort(
    (a, b) => Number(!!b.children) - Number(!!a.children) || collator.compare(a.name, b.name),
  )
  for (const { children } of nodes) if (children) sortNodes(children)
  return nodes
}

/** Turns files into a tree, folders first. Paths inside `root` are shown relative to it. */
export const buildFileTree = (files: FileEntry[], root = '') => {
  const normalize = (path: string) => path.replaceAll('\\', '/')
  const prefix = `${normalize(root).replace(/\/+$/, '')}/`
  const tree: FileNode[] = []

  for (const { path: rawPath, progress } of files) {
    const path = normalize(rawPath)
    const relative = path.startsWith(prefix) ? path.slice(prefix.length) : path
    const folders = relative.split('/').filter(Boolean)
    const file = folders.pop()
    if (!file) continue

    let level = tree
    for (const name of folders) {
      let folder = level.find((node) => node.children && node.name === name)
      if (!folder) level.push((folder = { name, children: [] }))
      level = folder.children!
    }
    level.push({ name: file, progress })
  }

  return sortNodes(tree)
}
</script>

<script setup lang="ts">
import ProgressBar from '@/components/ProgressBar.vue'

type Props = {
  nodes: FileNode[]
  disabled?: boolean
}

const { nodes, disabled = false } = defineProps<Props>()
</script>

<template>
  <ul>
    <li v-for="node in nodes" :key="`${!!node.children}/${node.name}`">
      <details v-if="node.children" open>
        <summary
          class="flex cursor-pointer items-center gap-2 rounded-md px-2 py-1 select-none hover:bg-(--spectrum-gray-100)"
        >
          <sp-icon-chevron-right
            size="xs"
            class="shrink-0 transition-transform [[open]>summary>&]:rotate-90"
          />
          <sp-icon-folder size="s" class="shrink-0" />
          <span class="min-w-0 break-all">{{ node.name }}</span>
        </summary>
        <FileTree
          :nodes="node.children"
          :disabled="disabled"
          class="ml-3.5 border-l border-(--spectrum-gray-300) pl-2"
        />
      </details>
      <div v-else class="flex items-center gap-2 rounded-md px-2 py-1">
        <sp-icon-file size="s" class="ml-5.5 shrink-0 text-(--spectrum-gray-600)" />
        <span class="min-w-0 flex-1 break-all">{{ node.name }}</span>
        <ProgressBar
          class="w-40 shrink-0"
          :progress="node.progress"
          :disabled="disabled"
          :label="`Progress of ${node.name}`"
        />
      </div>
    </li>
  </ul>
</template>
