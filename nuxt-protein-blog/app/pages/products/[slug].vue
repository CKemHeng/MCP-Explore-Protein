<script setup lang="ts">
import { products, type Product } from '../../../data/products'

const route = useRoute()
const slug = route.params.slug as string

const product = computed<Product | undefined>(() =>
  products.find(p => p.slug === slug)
)

const relatedProducts = computed<Product[]>(() =>
  products.filter(p => p.slug !== slug).slice(0, 4)
)

const { addItem } = useCart()
const added = ref(false)

async function handleAddToCart() {
  if (!product.value) return

  await addItem(product.value.slug)
  added.value = true
  window.setTimeout(() => {
    added.value = false
  }, 1400)
}

useHead({
  title: product.value ? `${product.value.name} - ProFuel Nutrition` : 'Product Not Found',
})
</script>

<template>
  <div>
    <!-- Not Found -->
    <div v-if="!product" class="py-32 text-center">
      <h1 class="text-3xl font-bold text-gray-900 mb-4">Product Not Found</h1>
      <NuxtLink to="/products" class="text-primary-600 font-semibold hover:underline">Back to Products</NuxtLink>
    </div>

    <template v-else>
      <!-- Breadcrumb -->
      <div class="bg-gray-50 border-b border-gray-200">
        <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-3">
          <nav class="flex items-center gap-2 text-sm text-gray-500">
            <NuxtLink to="/" class="hover:text-primary-600 transition-colors">Home</NuxtLink>
            <span>/</span>
            <NuxtLink to="/products" class="hover:text-primary-600 transition-colors">Products</NuxtLink>
            <span>/</span>
            <span class="text-gray-900 font-medium">{{ product.name }}</span>
          </nav>
        </div>
      </div>

      <!-- Product Detail -->
      <section class="py-12 bg-white">
        <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div class="grid lg:grid-cols-2 gap-12">
            <!-- Image -->
            <div class="aspect-square rounded-2xl overflow-hidden bg-gray-100">
              <img
                :src="product.image"
                :alt="product.name"
                class="w-full h-full object-cover"
              />
            </div>

            <!-- Info -->
            <div class="space-y-6">
              <div>
                <div class="flex flex-wrap gap-2 mb-3">
                  <span class="px-3 py-1 rounded-full text-xs font-semibold bg-primary-100 text-primary-700">
                    {{ product.brand }}
                  </span>
                  <span v-if="product.badge" class="px-3 py-1 rounded-full text-xs font-semibold bg-primary-100 text-primary-700">
                    {{ product.badge }}
                  </span>
                  <span v-if="product.originalPrice" class="px-3 py-1 rounded-full text-xs font-semibold bg-red-100 text-red-700">
                    On Sale
                  </span>
                  <span class="px-3 py-1 rounded-full text-xs font-semibold bg-gray-100 text-gray-700">
                    {{ product.category }}
                  </span>
                </div>
                <h1 class="text-3xl font-extrabold text-gray-900 mb-3">{{ product.name }}</h1>
                <!-- Rating -->
                <div class="flex items-center gap-2 mb-2">
                  <div class="flex gap-0.5">
                    <svg v-for="i in 5" :key="i" class="h-5 w-5" :class="i <= Math.round(product.rating) ? 'text-yellow-400' : 'text-gray-200'" fill="currentColor" viewBox="0 0 20 20">
                      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z"/>
                    </svg>
                  </div>
                  <span class="font-medium text-gray-900">{{ product.rating }}</span>
                  <span class="text-gray-500">({{ product.reviews.toLocaleString() }} reviews)</span>
                </div>
                <p class="text-gray-600 leading-relaxed mt-4">{{ product.description }}</p>
              </div>

              <!-- Price -->
              <div class="flex items-baseline gap-3 p-4 bg-gray-50 rounded-xl">
                <span class="text-3xl font-extrabold text-gray-900">${{ product.price.toFixed(2) }}</span>
                <span v-if="product.originalPrice" class="text-lg text-gray-400 line-through">${{ product.originalPrice.toFixed(2) }}</span>
                <span v-if="product.originalPrice" class="text-sm font-semibold text-red-600">
                  Save ${{ (product.originalPrice - product.price).toFixed(2) }}
                </span>
              </div>

              <!-- Features -->
              <div>
                <h3 class="font-semibold text-gray-900 mb-3">Key Features</h3>
                <ul class="space-y-2">
                  <li v-for="feature in product.features" :key="feature" class="flex items-center gap-2 text-sm text-gray-600">
                    <svg class="h-5 w-5 text-primary-500 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                    </svg>
                    {{ feature }}
                  </li>
                </ul>
              </div>

              <!-- Add to Cart -->
              <div class="flex gap-3">
                <button
                  type="button"
                  :disabled="!product.inStock"
                  class="flex-1 rounded-xl bg-primary-600 px-8 py-4 font-bold text-white hover:bg-primary-700 disabled:bg-gray-300 disabled:shadow-none disabled:cursor-not-allowed transition-colors shadow-lg shadow-primary-200 text-lg"
                  @click="handleAddToCart"
                >
                  {{ added ? 'Added to Cart' : product.inStock ? `Add to Cart - $${product.price.toFixed(2)}` : 'Out of Stock' }}
                </button>
                <button class="shrink-0 rounded-xl border-2 border-gray-200 p-4 text-gray-400 hover:text-red-500 hover:border-red-200 transition-colors" aria-label="Add to wishlist">
                  <svg class="h-6 w-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z" />
                  </svg>
                </button>
              </div>

              <!-- Guarantee -->
              <p class="flex items-center gap-2 text-sm text-gray-500">
                <svg class="h-5 w-5 text-primary-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
                </svg>
                30-Day Money-Back Guarantee | Free Shipping Over $50
              </p>
            </div>
          </div>
        </div>
      </section>

      <!-- Related Products -->
      <section v-if="relatedProducts.length" class="py-16 bg-gray-50">
        <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <h2 class="text-2xl font-extrabold text-gray-900 mb-8">You May Also Like</h2>
          <div class="grid sm:grid-cols-2 lg:grid-cols-4 gap-6">
            <ProductCard
              v-for="rp in relatedProducts"
              :key="rp.id"
              :product="rp"
            />
          </div>
        </div>
      </section>
    </template>
  </div>
</template>
