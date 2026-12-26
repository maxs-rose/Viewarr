import { createRouter, createWebHistory } from 'vue-router'

import { modules } from '@/modules'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: { name: modules[0].name } },
    ...modules.map(({ name, path, view }) => ({ name, path, component: view })),
  ],
})

export default router
