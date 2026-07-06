<script setup lang="ts">
import type { Product } from '../../data/products'

const props = defineProps<{
  product: Product
}>()

const { addItem } = useCart()
const added = ref(false)

function formatPrice(price: number): string {
  return `$${price.toFixed(2)}`
}

async function handleAddToCart() {
  await addItem(props.product.slug)
  added.value = true
  window.setTimeout(() => {
    added.value = false
  }, 1400)
}
</script>

<template>
  <article
    class="group bg-white rounded-2xl border border-gray-200 overflow-hidden hover:shadow-lg hover:border-primary-200 transition-all duration-300 flex flex-col"
  >
    <!-- Image -->
    <div class="relative aspect-square overflow-hidden bg-gray-100">
      <img
        :src="product.image"
        :alt="product.name"
        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-500"
        loading="lazy"
      />
      <!-- Badge -->
      <span
        v-if="product.badge"
        class="absolute top-3 left-3 px-2.5 py-1 rounded-full text-xs font-semibold"
        :class="{
          'bg-primary-500 text-white': product.badge === 'Best Seller' || product.badge === 'Popular' || product.badge === 'New',
          'bg-green-100 text-green-800': product.badge === 'Vegan',
          'bg-accent-500 text-white': product.badge === 'Bulking'
        }"
      >
        {{ product.badge }}
      </span>
      <!-- Sale badge -->
      <span
        v-if="product.originalPrice"
        class="absolute top-3 right-3 px-2.5 py-1 rounded-full text-xs font-semibold bg-red-500 text-white"
      >
        Sale
      </span>
    </div>

    <!-- Content -->
    <NuxtLink :to="`/products/${product.slug}`" class="p-4 flex flex-col flex-1">
      <div class="flex items-center gap-2 mb-1">
        <span class="text-xs font-semibold text-primary-600 bg-primary-50 px-2 py-0.5 rounded">{{ product.brand }}</span>
        <span class="text-xs text-gray-400">{{ product.category }}</span>
      </div>
      <h3 class="font-semibold text-gray-900 mb-1 group-hover:text-primary-600 transition-colors line-clamp-2">
        {{ product.name }}
      </h3>

      <!-- Rating -->
      <div class="flex items-center gap-1.5 mb-3">
        <div class="flex gap-0.5">
          <svg v-for="i in 5" :key="i" class="h-3.5 w-3.5" :class="i <= Math.round(product.rating) ? 'text-yellow-400' : 'text-gray-200'" fill="currentColor" viewBox="0 0 20 20">
            <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z"/>
          </svg>
        </div>
        <span class="text-xs text-gray-500">({{ product.reviews.toLocaleString() }})</span>
      </div>

      <!-- Price -->
      <div class="mt-auto flex items-baseline gap-2">
        <span class="text-xl font-bold text-gray-900">{{ formatPrice(product.price) }}</span>
        <span v-if="product.originalPrice" class="text-sm text-gray-400 line-through">{{ formatPrice(product.originalPrice) }}</span>
      </div>
    </NuxtLink>

    <div class="px-4 pb-4">
      <button
        type="button"
        :disabled="!product.inStock"
        class="w-full rounded-xl bg-primary-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-primary-700 disabled:bg-gray-300 disabled:cursor-not-allowed transition-colors"
        @click="handleAddToCart"
      >
        {{ added ? 'Added' : product.inStock ? 'Add to Cart' : 'Out of Stock' }}
      </button>
    </div>
  </article>
</template>
