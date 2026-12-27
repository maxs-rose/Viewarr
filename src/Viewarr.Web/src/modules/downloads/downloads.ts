import {
  DownloadJobStatus,
  type DownloadFileProgress,
  type DownloadResponse,
} from '@/lib/clients/Api'
import { useApi } from '@/lib/useApi'
import { CancelledError, QueryClient, useMutation, useQuery } from '@tanstack/vue-query'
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

export const timeRemainingOf = ({
  status,
  isMetadataDownload,
  completedLength,
  totalLength,
  downloadSpeed,
}: DownloadResponse) => {
  if (status !== DownloadJobStatus.Downloading || isMetadataDownload) return undefined
  if (totalLength <= 0 || downloadSpeed <= 0) return undefined

  return Math.max(0, totalLength - completedLength) / downloadSpeed
}

export const formatTimeRemaining = (seconds?: number) => {
  if (seconds === undefined) return '—'

  const total = Math.ceil(seconds)
  const days = Math.floor(total / 86_400)
  const hours = Math.floor((total % 86_400) / 3_600)
  const minutes = Math.floor((total % 3_600) / 60)

  if (days > 0) return `${days}d ${hours}h`
  if (hours > 0) return `${hours}h ${minutes}m`
  if (minutes > 0) return `${minutes}m ${total % 60}s`
  return `${total}s`
}

export const useDownloads = () => {
  const query = useQuery({
    queryKey: ['downloads'],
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

const downloadData = async (id: string, signal: AbortSignal) => {
  const api = useApi()

  const res = await api.downloads.getDownloadProgressEndpoint({ downloadId: id }, { signal })

  if (!res.ok) throw new Error('Failed to get download')

  return res.data
}

export const useDownload = (id: MaybeRef<string>) => {
  const query = useQuery({
    queryKey: ['downloads', id] as const,
    queryFn: async ({ queryKey, signal }) => {
      const [, id] = queryKey

      return await downloadData(id, signal)
    },
  })

  return { ...query }
}

export const updateDownload = async (id: string, client: QueryClient) => {
  const data = client.getQueryData<Record<string, DownloadResponse>>(['downloads'])

  if (!data) return
  if (!(id in data)) {
    await client.invalidateQueries({
      queryKey: ['downloads'],
      exact: true,
    })
    return
  }

  await client.cancelQueries({ queryKey: ['downloads', id], exact: true })

  try {
    const download = await client.query({
      queryKey: ['downloads', id] as const,
      queryFn: async ({ queryKey, signal }) => {
        const [, id] = queryKey

        return await downloadData(id, signal)
      },
      staleTime: 0,
    })

    client.setQueryData<Record<string, DownloadResponse>>(['downloads'], (x) => {
      if (!x) return

      return { ...x, [id]: download }
    })
  } catch (err) {
    if (err instanceof CancelledError) return

    await client.invalidateQueries({ queryKey: ['downloads'], exact: true })
  }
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
      await client.invalidateQueries({ queryKey: ['downloads'], exact: true })
    },
  })

export const useDhtNodes = () =>
  useQuery({
    queryKey: ['dht', 'count'],
    refetchInterval: 30_000,
    queryFn: async ({ signal }) => {
      const api = useApi()

      const res = await api.downloads.getDhtNodeCountEndpoint({ signal })

      if (!res.ok) return { iPv4: 0, iPv6: 0 }

      return res.data
    },
  })
