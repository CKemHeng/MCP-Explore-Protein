<script setup lang="ts">
import { products } from '../../data/products'
import { posts, getLatestPosts } from '../../data/posts'

const featuredProducts = products.slice(0, 4)
const latestPosts = getLatestPosts(3)

const testimonials = [
  {
    name: 'Marcus J.',
    role: 'Bodybuilder',
    image: 'https://images.unsplash.com/photo-1568602471122-7832951cc4c5?w=100&h=100&fit=crop&crop=face',
    text: 'ProFuel Whey Isolate transformed my post-workout recovery. I\'ve gained 12lbs of lean muscle in 3 months!'
  },
  {
    name: 'Emily R.',
    role: 'CrossFit Athlete',
    image: 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=100&h=100&fit=crop&crop=face',
    text: 'As someone with dairy issues, Plant Power is a game-changer. Finally a plant protein that actually tastes good!'
  },
  {
    name: 'David K.',
    role: 'Marathon Runner',
    image: 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=100&h=100&fit=crop&crop=face',
    text: 'The Casein Night keeps me recovering during marathon training. I wake up feeling fresh and ready to run.'
  }
]

const stats = [
  { value: '50K+', label: 'Happy Customers' },
  { value: '4.8', label: 'Average Rating' },
  { value: '98%', label: 'Satisfaction Rate' },
  { value: '30-Day', label: 'Money Back Guarantee' }
]
</script>

<template>
  <div>
    <!-- Hero Section -->
    <section class="relative bg-gradient-to-br from-primary-700 via-primary-800 to-primary-900 text-white">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-20 lg:py-28">
        <div class="grid lg:grid-cols-2 gap-12 items-center">
          <div class="space-y-6">
            <span class="inline-flex items-center gap-2 bg-white/20 backdrop-blur px-4 py-1.5 rounded-full text-sm font-medium">
              🔬 Science-Backed Nutrition
            </span>
            <h1 class="text-4xl sm:text-5xl lg:text-6xl font-extrabold leading-tight">
              Premium Protein for <span class="text-primary-300">Peak Performance</span>
            </h1>
            <p class="text-lg text-primary-100 leading-relaxed max-w-lg">
              Fuel your body with the highest quality protein supplements. From whey isolate to plant-based blends — we've got your nutrition covered.
            </p>
            <div class="flex flex-wrap gap-4">
              <NuxtLink
                to="/products"
                class="inline-flex items-center gap-2 rounded-xl bg-white px-6 py-3 font-semibold text-primary-700 hover:bg-primary-50 transition-colors shadow-lg"
              >
                Shop Products
                <svg class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7l5 5m0 0l-5 5m5-5H6" />
                </svg>
              </NuxtLink>
              <NuxtLink
                to="/blog"
                class="inline-flex items-center gap-2 rounded-xl border-2 border-white/30 px-6 py-3 font-semibold text-white hover:bg-white/10 transition-colors"
              >
                Read Our Blog
              </NuxtLink>
            </div>
          </div>
          <div class="hidden lg:flex justify-center">
            <div class="relative">
              <div class="w-80 h-80 bg-primary-500/30 rounded-full blur-3xl absolute -inset-10" />
              <img
                src="https://images.unsplash.com/photo-1622485832351-3f2c1004a1a2?w=500&h=500&fit=crop"
                alt="ProFuel Protein"
                class="relative w-72 h-72 object-cover rounded-3xl shadow-2xl"
              />
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Stats -->
    <section class="border-b border-gray-200 bg-white">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-12">
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-8">
          <div v-for="stat in stats" :key="stat.label" class="text-center">
            <p class="text-3xl font-extrabold text-primary-600">{{ stat.value }}</p>
            <p class="text-sm text-gray-500 mt-1">{{ stat.label }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- Featured Products -->
    <section class="bg-gray-50 py-20">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-12">
          <div>
            <h2 class="text-3xl font-extrabold text-gray-900">Featured Products</h2>
            <p class="text-gray-600 mt-2">Our most popular protein supplements, trusted by thousands.</p>
          </div>
          <NuxtLink
            to="/products"
            class="inline-flex items-center gap-2 text-sm font-semibold text-primary-600 hover:text-primary-700 transition-colors"
          >
            View All Products
            <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7l5 5m0 0l-5 5m5-5H6" />
            </svg>
          </NuxtLink>
        </div>
        <div class="grid sm:grid-cols-2 lg:grid-cols-4 gap-6">
          <ProductCard
            v-for="product in featuredProducts"
            :key="product.id"
            :product="product"
          />
        </div>
      </div>
    </section>

    <!-- Why Choose Us -->
    <section class="py-20 bg-white">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-16">
          <h2 class="text-3xl font-extrabold text-gray-900">Why Choose ProFuel?</h2>
          <p class="text-gray-600 mt-3 max-w-2xl mx-auto">We're committed to quality, transparency, and results.</p>
        </div>
        <div class="grid md:grid-cols-3 gap-10">
          <div class="text-center p-8 rounded-2xl bg-gray-50 hover:bg-primary-50 transition-colors">
            <div class="w-14 h-14 bg-primary-100 rounded-xl flex items-center justify-center mx-auto mb-5">
              <svg class="h-7 w-7 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
              </svg>
            </div>
            <h3 class="text-lg font-bold text-gray-900 mb-2">Third-Party Tested</h3>
            <p class="text-gray-600 text-sm leading-relaxed">Every batch is independently tested for purity, potency, and safety. You get exactly what's on the label.</p>
          </div>
          <div class="text-center p-8 rounded-2xl bg-gray-50 hover:bg-primary-50 transition-colors">
            <div class="w-14 h-14 bg-primary-100 rounded-xl flex items-center justify-center mx-auto mb-5">
              <svg class="h-7 w-7 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" />
              </svg>
            </div>
            <h3 class="text-lg font-bold text-gray-900 mb-2">Fast-Absorbing Formulas</h3>
            <p class="text-gray-600 text-sm leading-relaxed">Optimized amino acid profiles and advanced filtration ensure maximum absorption and results.</p>
          </div>
          <div class="text-center p-8 rounded-2xl bg-gray-50 hover:bg-primary-50 transition-colors">
            <div class="w-14 h-14 bg-primary-100 rounded-xl flex items-center justify-center mx-auto mb-5">
              <svg class="h-7 w-7 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z" />
              </svg>
            </div>
            <h3 class="text-lg font-bold text-gray-900 mb-2">Great Taste, Clean Ingredients</h3>
            <p class="text-gray-600 text-sm leading-relaxed">No artificial sweeteners, fillers, or junk. Just delicious protein that mixes perfectly every time.</p>
          </div>
        </div>
      </div>
    </section>

    <!-- Latest Blog Posts -->
    <section class="bg-gray-50 py-20">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-12">
          <div>
            <h2 class="text-3xl font-extrabold text-gray-900">Nutrition Insights</h2>
            <p class="text-gray-600 mt-2">Expert advice on protein, training, and nutrition.</p>
          </div>
          <NuxtLink
            to="/blog"
            class="inline-flex items-center gap-2 text-sm font-semibold text-primary-600 hover:text-primary-700 transition-colors"
          >
            Read All Articles
            <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7l5 5m0 0l-5 5m5-5H6" />
            </svg>
          </NuxtLink>
        </div>
        <div class="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
          <BlogCard
            v-for="post in latestPosts"
            :key="post.id"
            :post="post"
          />
        </div>
      </div>
    </section>

    <!-- Testimonials -->
    <section class="py-20 bg-white">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <h2 class="text-3xl font-extrabold text-gray-900 text-center mb-14">What Our Customers Say</h2>
        <div class="grid md:grid-cols-3 gap-8">
          <div v-for="t in testimonials" :key="t.name"
               class="bg-gray-50 rounded-2xl p-8">
            <div class="flex gap-0.5 mb-4">
              <svg v-for="i in 5" :key="i" class="h-5 w-5 text-yellow-400" fill="currentColor" viewBox="0 0 20 20">
                <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z"/>
              </svg>
            </div>
            <p class="text-gray-700 leading-relaxed mb-6">"{{ t.text }}"</p>
            <div class="flex items-center gap-3">
              <img :src="t.image" :alt="t.name" class="w-10 h-10 rounded-full object-cover" loading="lazy" />
              <div>
                <p class="font-semibold text-gray-900 text-sm">{{ t.name }}</p>
                <p class="text-xs text-gray-500">{{ t.role }}</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- CTA -->
    <section class="py-20 bg-gradient-to-r from-primary-600 to-primary-700">
      <div class="mx-auto max-w-3xl px-4 text-center">
        <h2 class="text-3xl font-extrabold text-white mb-4">Ready to Fuel Your Performance?</h2>
        <p class="text-primary-100 mb-8 text-lg">Join 50,000+ customers who trust ProFuel for their nutrition needs.</p>
        <NuxtLink
          to="/products"
          class="inline-flex items-center gap-2 rounded-xl bg-white px-8 py-4 font-bold text-primary-600 hover:bg-primary-50 transition-colors shadow-lg text-lg"
        >
          Browse All Products
          <svg class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7l5 5m0 0l-5 5m5-5H6" />
          </svg>
        </NuxtLink>
      </div>
    </section>
  </div>
</template>