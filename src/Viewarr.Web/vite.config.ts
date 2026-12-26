import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import tailwindcss from '@tailwindcss/vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue({
      template: {
        compilerOptions: {
          // Spectrum Web Components are custom elements, not Vue components.
          // `overlay-trigger` is the only one without the `sp-` prefix.
          isCustomElement: (tag) => tag.startsWith('sp-') || tag === 'overlay-trigger',
        },
      },
    }),
    tailwindcss(),
    vueDevTools(),
  ],
  server: {
    proxy: {
      // Aspire sets VIEWARRAPI_HTTP; the fallback is the API's own launch profile.
      '/api': process.env.VIEWARRAPI_HTTP ?? 'http://localhost:5043',
    },
  },
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
})
