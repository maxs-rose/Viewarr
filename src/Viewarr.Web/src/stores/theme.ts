import { computed, ref, watchEffect } from 'vue'
import { defineStore } from 'pinia'

const preferences = ['system', 'light', 'dark'] as const
export type ThemePreference = (typeof preferences)[number]

const storageKey = 'viewarr-theme'

const loadPreference = (): ThemePreference => {
  const saved = localStorage.getItem(storageKey)
  return preferences.find((preference) => preference === saved) ?? 'system'
}

export const useThemeStore = defineStore('theme', () => {
  const systemDark = window.matchMedia('(prefers-color-scheme: dark)')
  const systemIsDark = ref(systemDark.matches)
  systemDark.addEventListener('change', (event) => (systemIsDark.value = event.matches))

  const preference = ref(loadPreference())

  const color = computed(() => {
    if (preference.value !== 'system') return preference.value
    return systemIsDark.value ? 'dark' : 'light'
  })

  watchEffect(() => localStorage.setItem(storageKey, preference.value))

  watchEffect(() => {
    // Drives Tailwind's `dark:` variant (see main.css) and native UI such as scrollbars.
    document.documentElement.dataset.theme = color.value
    document.documentElement.style.colorScheme = color.value
  })

  /** Switches to the next preference: system, light, dark. */
  const cycle = () => {
    const next = (preferences.indexOf(preference.value) + 1) % preferences.length
    preference.value = preferences[next] ?? 'system'
  }

  return { preference, color, cycle }
})
