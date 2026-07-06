<script setup lang="ts">
const { isAuthenticated, username, logout } = useAuth()
const { itemCount } = useCart()
const isOpen = ref(false)
const route = useRoute()

const navLinks = [
  { label: 'Home', to: '/' },
  { label: 'Products', to: '/products' },
  { label: 'Blog', to: '/blog' },
  { label: 'Contact', to: '/contact' },
]

function isActive(path: string): boolean {
  if (path === '/') return route.path === '/'
  return route.path.startsWith(path)
}
</script>

<template>
  <nav class="sticky top-0 z-50 bg-white/95 backdrop-blur border-b border-gray-200">
    <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
      <div class="flex h-16 items-center justify-between">
        <!-- Logo -->
        <NuxtLink to="/" class="flex items-center gap-2 font-bold text-xl text-primary-600">
          <span class="text-2xl">💪</span>
          <span>ProFuel</span>
        </NuxtLink>

        <!-- Desktop Nav -->
        <div class="hidden md:flex items-center gap-8">
          <NuxtLink
            v-for="link in navLinks"
            :key="link.to"
            :to="link.to"
            class="text-sm font-medium transition-colors"
            :class="isActive(link.to) ? 'text-primary-600' : 'text-gray-600 hover:text-primary-600'"
          >
            {{ link.label }}
          </NuxtLink>
          <NuxtLink
            to="/cart"
            class="relative text-sm font-medium transition-colors"
            :class="isActive('/cart') ? 'text-primary-600' : 'text-gray-600 hover:text-primary-600'"
          >
            Cart
            <span
              v-if="itemCount"
              class="ml-1 inline-flex min-w-5 items-center justify-center rounded-full bg-primary-600 px-1.5 py-0.5 text-xs font-bold text-white"
            >
              {{ itemCount }}
            </span>
          </NuxtLink>

          <!-- Auth Links (Desktop) -->
          <template v-if="isAuthenticated">
            <span class="text-sm text-gray-500">👋 {{ username }}</span>
            <button
              @click="logout"
              class="text-sm font-medium text-gray-600 hover:text-red-600 transition-colors"
            >
              Logout
            </button>
          </template>
          <template v-else>
            <NuxtLink
              to="/login"
              class="text-sm font-medium text-gray-600 hover:text-primary-600 transition-colors"
            >
              Sign In
            </NuxtLink>
            <NuxtLink
              to="/products"
              class="inline-flex items-center gap-2 rounded-lg bg-primary-600 px-4 py-2 text-sm font-semibold text-white hover:bg-primary-700 transition-colors"
            >
              Shop Now
            </NuxtLink>
          </template>
        </div>

        <!-- Mobile menu button -->
        <button
          class="md:hidden rounded-lg p-2 text-gray-600 hover:bg-gray-100"
          @click="isOpen = !isOpen"
        >
          <svg v-if="!isOpen" class="h-6 w-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
          </svg>
          <svg v-else class="h-6 w-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>

      <!-- Mobile Nav -->
      <div v-if="isOpen" class="md:hidden border-t border-gray-200 py-4 space-y-3">
        <NuxtLink
          v-for="link in navLinks"
          :key="link.to"
          :to="link.to"
          class="block rounded-lg px-3 py-2 text-base font-medium transition-colors"
          :class="isActive(link.to) ? 'bg-primary-50 text-primary-600' : 'text-gray-600 hover:bg-gray-50 hover:text-primary-600'"
          @click="isOpen = false"
        >
          {{ link.label }}
        </NuxtLink>
        <NuxtLink
          to="/cart"
          class="block rounded-lg px-3 py-2 text-base font-medium transition-colors"
          :class="isActive('/cart') ? 'bg-primary-50 text-primary-600' : 'text-gray-600 hover:bg-gray-50 hover:text-primary-600'"
          @click="isOpen = false"
        >
          Cart <span v-if="itemCount">({{ itemCount }})</span>
        </NuxtLink>

        <!-- Auth Links (Mobile) -->
        <template v-if="isAuthenticated">
          <div class="px-3 py-2 text-base font-medium text-gray-500">
            👋 {{ username }}
          </div>
          <button
            @click="logout(); isOpen = false"
            class="block w-full text-left rounded-lg px-3 py-2 text-base font-medium text-red-600 hover:bg-red-50 transition-colors"
          >
            Logout
          </button>
        </template>
        <template v-else>
          <NuxtLink
            to="/login"
            class="block rounded-lg px-3 py-2 text-base font-medium text-gray-600 hover:bg-gray-50 hover:text-primary-600 transition-colors"
            @click="isOpen = false"
          >
            Sign In
          </NuxtLink>
          <NuxtLink
            to="/products"
            class="block rounded-lg bg-primary-600 px-3 py-2 text-base font-semibold text-white text-center hover:bg-primary-700 transition-colors"
            @click="isOpen = false"
          >
            Shop Now
          </NuxtLink>
        </template>
      </div>
    </div>
  </nav>
</template>
