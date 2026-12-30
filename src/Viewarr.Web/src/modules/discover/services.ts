import type { ServiceConfigurationResponse, UpdateServiceRequest } from '@/lib/clients/Api'
import { useApi } from '@/lib/useApi'
import { useMutation, useQuery, type QueryClient } from '@tanstack/vue-query'

export type ServiceType = ServiceConfigurationResponse['$type']

export const serviceTypes: Record<
  ServiceType,
  { name: string; description: string; example: string; request: UpdateServiceRequest['$type'] }
> = {
  SonarrServiceConfigurationResponse: {
    name: 'Sonarr',
    description: 'Manages your TV show downloads.',
    example: 'http://localhost:8989',
    request: 'UpdateSonarrServiceRequest',
  },
  JellyfinServiceConfigurationResponse: {
    name: 'Jellyfin',
    description: 'Streams your media library.',
    example: 'http://localhost:8096',
    request: 'UpdateJellyfinServiceRequest',
  },
}

// The API key is dropped, so it never reaches the query cache.
const withoutKey = ({ apiKey: _apiKey, ...service }: ServiceConfigurationResponse) => service

type CachedService = ReturnType<typeof withoutKey>

const updateCache = (client: QueryClient, update: (services: CachedService[]) => CachedService[]) =>
  client.setQueryData<CachedService[]>(['services'], (services) => services && update(services))

export const useConnections = () =>
  useQuery({
    queryKey: ['services'],
    queryFn: async ({ signal }) => {
      const res = await useApi().discovery.listServicesEndpoint({ signal })

      if (!res.ok) throw new Error('Failed to fetch connections')

      return res.data.map(withoutKey)
    },
  })

export const useConnect = () =>
  useMutation({
    mutationKey: ['services', 'connect'],
    mutationFn: async (request: UpdateServiceRequest) => {
      const res = await useApi().discovery.updateServiceEndpoint(request)

      return { status: res.status, service: res.ok ? withoutKey(res.data) : undefined }
    },
    onSuccess: ({ service }, _variables, _result, { client }) => {
      if (!service) return

      updateCache(client, (services) =>
        [...services, service].sort((a, b) => a.name.localeCompare(b.name)),
      )
    },
  })

export const useDisconnect = () =>
  useMutation({
    mutationKey: ['services', 'disconnect'],
    mutationFn: async (id: number) => {
      const res = await useApi().discovery.deleteServiceEndpoint({ id })

      if (!res.ok && res.status !== 404) throw new Error('Failed to remove the connection')
    },
    onSuccess: (_data, id, _result, { client }) => {
      updateCache(client, (services) => services.filter((service) => service.id !== id))
    },
  })
