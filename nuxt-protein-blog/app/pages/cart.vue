<script setup lang="ts">
import { products } from '../../data/products'

definePageMeta({
  title: 'Cart - ProFuel'
})

const { detailedItems, subtotal, setQuantity, removeItem, clearCart } = useCart()

const shipping = computed(() => subtotal.value >= 50 || subtotal.value === 0 ? 0 : 7.99)
const total = computed(() => subtotal.value + shipping.value)
</script>

<template>
  <div class="bg-gray-50 min-h-[80vh]">
    <section class="bg-white border-b border-gray-200">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-10">
        <h1 class="text-3xl font-extrabold text-gray-900">Cart</h1>
      </div>
    </section>

    <section class="py-10">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div v-if="detailedItems.length === 0" class="rounded-xl border border-gray-200 bg-white p-10 text-center">
          <h2 class="text-xl font-bold text-gray-900 mb-2">Your cart is empty</h2>
          <NuxtLink to="/products" class="inline-flex rounded-xl bg-primary-600 px-5 py-3 text-sm font-semibold text-white hover:bg-primary-700">
            Shop Products
          </NuxtLink>
        </div>

        <div v-else class="grid gap-8 lg:grid-cols-[1fr_360px]">
          <div class="space-y-4">
            <article
              v-for="item in detailedItems"
              :key="item.productSlug"
              class="grid gap-4 rounded-xl border border-gray-200 bg-white p-4 sm:grid-cols-[96px_1fr_auto]"
            >
              <img
                :src="item.product!.image"
                :alt="item.product!.name"
                class="h-24 w-24 rounded-lg object-cover"
              />
              <div>
                <NuxtLink :to="`/products/${item.product!.slug}`" class="font-bold text-gray-900 hover:text-primary-600">
                  {{ item.product!.name }}
                </NuxtLink>
                <p class="text-sm text-gray-500">{{ item.product!.brand }} / {{ item.product!.category }}</p>
                <p class="mt-2 font-semibold text-gray-900">${{ item.product!.price.toFixed(2) }}</p>
              </div>
              <div class="flex items-center gap-3 sm:flex-col sm:items-end sm:justify-between">
                <input
                  :value="item.quantity"
                  type="number"
                  min="1"
                  max="999"
                  class="w-20 rounded-lg border border-gray-300 px-3 py-2 text-sm"
                  @change="setQuantity(item.productSlug, Number(($event.target as HTMLInputElement).value))"
                />
                <button
                  type="button"
                  class="text-sm font-medium text-red-600 hover:text-red-700"
                  @click="removeItem(item.productSlug)"
                >
                  Remove
                </button>
              </div>
            </article>
          </div>

          <aside class="h-fit rounded-xl border border-gray-200 bg-white p-6">
            <h2 class="text-lg font-bold text-gray-900">Order Summary</h2>
            <div class="mt-5 space-y-3 text-sm">
              <div class="flex justify-between">
                <span class="text-gray-600">Subtotal</span>
                <span class="font-semibold text-gray-900">${{ subtotal.toFixed(2) }}</span>
              </div>
              <div class="flex justify-between">
                <span class="text-gray-600">Shipping</span>
                <span class="font-semibold text-gray-900">{{ shipping === 0 ? 'Free' : `$${shipping.toFixed(2)}` }}</span>
              </div>
              <div class="border-t border-gray-200 pt-3 flex justify-between text-base">
                <span class="font-bold text-gray-900">Total</span>
                <span class="font-extrabold text-gray-900">${{ total.toFixed(2) }}</span>
              </div>
            </div>
            <button
              type="button"
              class="mt-6 w-full rounded-xl bg-primary-600 px-5 py-3 text-sm font-semibold text-white hover:bg-primary-700"
            >
              Checkout
            </button>
            <button
              type="button"
              class="mt-3 w-full rounded-xl border border-gray-300 px-5 py-3 text-sm font-semibold text-gray-700 hover:bg-gray-50"
              @click="clearCart"
            >
              Clear Cart
            </button>
          </aside>
        </div>
      </div>
    </section>
  </div>
</template>
