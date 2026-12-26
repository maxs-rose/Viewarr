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
          isCustomElement: (tag) => tag.startsWith('sp-'),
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
