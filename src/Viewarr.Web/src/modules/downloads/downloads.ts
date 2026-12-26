import type { DownloadStatus } from '@/modules/downloads/components/DownloadStatusTag.vue'
import { reactive } from 'vue'

export type Download = {
  id: string
  name: string
  status: DownloadStatus
  infoHash: string
  totalLength: number
  completedLength: number
  downloadSpeed: number
  files: string[]
  dir: string
}

// Sample data until the page loads `GET /api/downloads`.
export const downloads = reactive<Download[]>([
  {
    id: '1',
    name: 'ubuntu-26.04',
    status: 'downloading',
    infoHash: '0123456789abcdef0123456789abcdef01234567',
    totalLength: 5_800_000_000,
    completedLength: 2_436_000_000,
    downloadSpeed: 10_000_000,
    files: [
      '/downloads/ubuntu-26.04/ubuntu-26.04.iso',
      '/downloads/ubuntu-26.04/README.txt',
      '/downloads/ubuntu-26.04/checksums/SHA256SUMS',
      '/downloads/ubuntu-26.04/checksums/signatures/SHA256SUMS.gpg',
    ],
    dir: '/downloads/ubuntu-26.04',
  },
  {
    id: '2',
    name: 'debian-13',
    status: 'finished',
    infoHash: '89abcdef0123456789abcdef0123456789abcdef',
    totalLength: 790_000_000,
    completedLength: 790_000_000,
    downloadSpeed: 0,
    files: ['/downloads/debian-13/debian-13-netinst.iso', '/downloads/debian-13/SHA512SUMS'],
    dir: '/downloads/debian-13',
  },
  {
    id: '3',
    name: 'something else',
    status: 'pending',
    infoHash: '89abcdef0123456789abcdef0123456789abcdef',
    totalLength: 790_000_000,
    completedLength: 790_000_000,
    downloadSpeed: 0,
    files: ['/downloads/debian-13/debian-13-netinst.iso', '/downloads/debian-13/SHA512SUMS'],
    dir: '/downloads/debian-13',
  },
  {
    id: '4',
    name: 'fedora-43',
    status: 'failed',
    infoHash: 'fedcba9876543210fedcba9876543210fedcba98',
    totalLength: 2_600_000_000,
    completedLength: 1_690_000_000,
    downloadSpeed: 0,
    files: ['/downloads/fedora-43/fedora-43-workstation.iso', '/downloads/fedora-43/CHECKSUM'],
    dir: '/downloads/fedora-43',
  },
])

export const removeDownload = (id: string) => {
  const index = downloads.findIndex((download) => download.id === id)
  if (index !== -1) downloads.splice(index, 1)
}

export const progressOf = ({ completedLength, totalLength }: Download) =>
  totalLength > 0 ? (completedLength / totalLength) * 100 : 0

/** Ended without finishing. */
export const isStopped = ({ status }: Download) => status === 'failed' || status === 'cancelled'

export const formatBytes = (bytes: number) => {
  const units = ['B', 'KB', 'MB', 'GB', 'TB']
  let unit = 0
  while (bytes >= 1000 && unit < units.length - 1) {
    bytes /= 1000
    unit++
  }
  return `${bytes.toLocaleString(undefined, { maximumFractionDigits: 1 })} ${units[unit]}`
}
