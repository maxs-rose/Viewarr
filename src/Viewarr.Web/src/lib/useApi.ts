import { ViewarrApi } from '@/lib/clients/Api'

let viewarrApi: ViewarrApi<undefined> | undefined = undefined

export const useApi = () => {
  if (viewarrApi) return viewarrApi

  viewarrApi = new ViewarrApi({ baseUrl: window.origin })
  return viewarrApi
}
