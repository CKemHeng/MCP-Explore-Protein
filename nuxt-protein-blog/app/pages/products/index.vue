<script setup lang="ts">
import { products } from '../../../data/products'

const route = useRoute()
const categoryFilter = computed(() => route.query.category as string || '')

const categories = computed(() => {
  const cats = new Set(products.map(p => p.category))
  return Array.from(cats)
})

const filteredProducts = computed(() => {
  if (!categoryFilter.value) return products
  return products.filter(p => p.category === categoryFilter.value)
})
</script>

<template>
  <div>
    <!-- Header -->
    <section class="bg-gradient-to-br from-primary-700 to-primary-800 text-white py-16">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center">
        <h1 class="text-4xl font-extrabold mb-3">Our Products</h1>
        <p class="text-primary-100 text-lg max-w-xl mx-auto">Premium protein supplements formulated for every goal, lifestyle, and preference.</p>
      </div>
    </section>

    <!-- Category Filter -->
    <section class="bg-white border-b border-gray-200 sticky top-16 z-40">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-4">
        <div class="flex flex-wrap items-center gap-2">
          <NuxtLink
            to="/products"
            class="px-4 py-2 rounded-full text-sm font-medium transition-colors"
            :class="!categoryFilter ? 'bg-primary-600 text-white shadow' : 'bg-gray-100 text-gray-600 hover:bg-gray-200'"
          >
            All
          </NuxtLink>
          <NuxtLink
            v-for="cat in categories"
            :key="cat"
            :to="`/products?category=${encodeURIComponent(cat)}`"
            class="px-4 py-2 rounded-full text-sm font-medium transition-colors"
            :class="categoryFilter === cat ? 'bg-primary-600 text-white shadow' : 'bg-gray-100 text-gray-600 hover:bg-gray-200'"
          >
            {{ cat }}
          </NuxtLink>
        </div>
      </div>
    </section>

    <!-- Products Grid -->
    <section class="py-12 bg-gray-50">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div v-if="filteredProducts.length === 0" class="text-center py-20">
          <p class="text-gray-500 text-lg">No products found in this category.</p>
          <NuxtLink to="/products" class="text-primary-600 font-semibold mt-2 inline-block hover:underline">Clear filter</NuxtLink>
        </div>
        <div v-else class="grid sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
          <ProductCard
            v-for="product in filteredProducts"
            :key="product.id"
            :product="product"
          />
        </div>
      </div>
    </section>
  </div>
</template>