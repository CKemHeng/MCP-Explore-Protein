<script setup lang="ts">
import { posts } from '../../../data/posts'

useHead({
  title: 'Nutrition & Fitness Blog - ProFuel',
})

const categories = [...new Set(posts.map(p => p.category))]
</script>

<template>
  <div>
    <!-- Header -->
    <section class="bg-gradient-to-br from-primary-700 to-primary-800 text-white py-16">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center">
        <h1 class="text-4xl font-extrabold mb-3">Nutrition & Fitness Blog</h1>
        <p class="text-primary-100 text-lg max-w-xl mx-auto">Expert-backed articles on protein, training, and healthy living.</p>
      </div>
    </section>

    <!-- Categories bar -->
    <section class="bg-white border-b border-gray-200">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-4">
        <div class="flex flex-wrap items-center gap-2">
          <span class="px-4 py-2 rounded-full text-sm font-medium bg-primary-600 text-white shadow">
            All
          </span>
          <span
            v-for="cat in categories"
            :key="cat"
            class="px-4 py-2 rounded-full text-sm font-medium bg-gray-100 text-gray-600"
          >
            {{ cat }}
          </span>
        </div>
      </div>
    </section>

    <!-- Posts Grid -->
    <section class="py-12 bg-gray-50">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
          <BlogCard
            v-for="post in posts"
            :key="post.id"
            :post="post"
          />
        </div>
      </div>
    </section>

    <!-- Newsletter -->
    <section class="py-16 bg-white">
      <div class="mx-auto max-w-2xl px-4 text-center">
        <h2 class="text-2xl font-extrabold text-gray-900 mb-3">Get Nutrition Tips in Your Inbox</h2>
        <p class="text-gray-600 mb-6">Weekly articles, recipes, and exclusive deals delivered straight to you.</p>
        <form class="flex gap-3 max-w-md mx-auto" @submit.prevent>
          <input
            type="email"
            placeholder="Enter your email"
            class="flex-1 rounded-xl border border-gray-300 px-4 py-3 text-sm focus:outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100 transition-colors"
          />
          <button
            type="submit"
            class="rounded-xl bg-primary-600 px-6 py-3 font-semibold text-white hover:bg-primary-700 transition-colors text-sm"
          >
            Subscribe
          </button>
        </form>
      </div>
    </section>
  </div>
</template>