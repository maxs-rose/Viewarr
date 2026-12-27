import {
  DownloadJobStatus,
  type DownloadFileProgress,
  type DownloadResponse,
} from '@/lib/clients/Api'
import { useApi } from '@/lib/useApi'
import { useMutation, useQuery } from '@tanstack/vue-query'
import { computed, type MaybeRef } from 'vue'

export const progressOf = ({ completedLength, totalLength }: DownloadResponse) =>
  totalLength > 0 ? (completedLength / totalLength) * 100 : 0

export const fileProgressOf = (
  { completedLength, length }: DownloadFileProgress,
  { status }: DownloadResponse,
) => {
  if (length > 0) return Math.floor((completedLength / length) * 100)
  return status === DownloadJobStatus.Finished ? 100 : 0
}

export const isStopped = ({ status }: DownloadResponse) =>
  status === DownloadJobStatus.Failed || status === DownloadJobStatus.Cancelled

export const formatByteRate = (bytes?: number) => {
  return `${formatBytes(bytes ?? 0)}/s`
}

export const formatBytes = (bytes: number) => {
  const units = ['B', 'KB', 'MB', 'GB', 'TB']
  let unit = 0
  while (bytes >= 1000 && unit < units.length - 1) {
    bytes /= 1000
    unit++
  }
  return `${bytes.toLocaleString(undefined, { maximumFractionDigits: 1 })} ${units[unit]}`
}

export const useDownloads = () => {
  const query = useQuery({
    queryKey: ['downloads'],
    refetchInterval: 1_000,
    queryFn: async ({ signal }) => {
      const api = useApi()

      const res = await api.downloads.getDownloadsEndpoint({ signal })

      if (!res.ok) throw new Error('Failed to fetch downloads')

      return res.data
    },
  })

  const ofStatus = (
    status: DownloadJobStatus,
    data: Record<string, DownloadResponse>,
  ): Record<string, DownloadResponse> => {
    return Object.fromEntries(
      Object.entries(data).filter(([, { status: s }]: [string, DownloadResponse]) => s === status),
    )
  }

  const byStatus = computed(() => {
    const data = query.data.value ?? {}

    return {
      all: data,
      [DownloadJobStatus.Pending]: ofStatus(DownloadJobStatus.Pending, data),
      [DownloadJobStatus.Downloading]: ofStatus(DownloadJobStatus.Downloading, data),
      [DownloadJobStatus.Finished]: ofStatus(DownloadJobStatus.Finished, data),
      [DownloadJobStatus.Failed]: ofStatus(DownloadJobStatus.Failed, data),
      [DownloadJobStatus.Cancelled]: ofStatus(DownloadJobStatus.Cancelled, data),
    }
  })

  const downloadSpeed = computed(() => {
    const data = query.data.value ?? {}

    return Object.values(ofStatus(DownloadJobStatus.Downloading, data)).reduce(
      (acc, { downloadSpeed }) => {
        return acc + downloadSpeed
      },
      0,
    )
  })

  return { ...query, byStatus, downloadSpeed }
}

export const useDownload = (id: MaybeRef<string>) => {
  const query = useQuery({
    queryKey: ['downloads', id] as const,
    refetchInterval: 1_000,
    queryFn: async ({ queryKey, signal }) => {
      const api = useApi()
      const [, id] = queryKey

      const res = await api.downloads.getDownloadProgressEndpoint({ downloadId: id }, { signal })

      if (!res.ok) throw new Error('Failed to get download')

      return res.data
    },
  })

  return { ...query }
}

export const useRemoveDownload = () =>
  useMutation<void, void, { id: string }>({
    mutationKey: ['downloads', 'remove'],
    mutationFn: async ({ id }) => {
      const api = useApi()

      const res = await api.downloads.removeDownloadEndpoint({ downloadId: id, removeFiles: true })

      if (!res.ok) throw new Error('Failed to remove download')

      return res.data
    },
    onSuccess: async (_, __, ___, { client }) => {
      await client.invalidateQueries({ queryKey: ['downloads'] })
    },
  })

export const useDhtNodes = () =>
  useQuery({
    queryKey: ['dht', 'count'],
    refetchInterval: 10_000,
    queryFn: async ({ signal }) => {
      const api = useApi()

      const res = await api.downloads.getDhtNodeCountEndpoint({ signal })

      if (!res.ok) return { iPv4: 0, iPv6: 0 }

      return res.data
    },
  })
