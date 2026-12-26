import { createRouter, createWebHistory } from 'vue-router'

import { modules } from '@/modules'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: modules[0].path },
    ...modules.map(({ name, path, view, children = [] }) => ({
      name,
      path,
      component: view,
      children,
    })),
  ],
})

export default router
