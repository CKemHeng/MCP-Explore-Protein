<script setup lang="ts">
import type { BlogPost } from '../../data/posts'

defineProps<{
  post: BlogPost
}>()

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}
</script>

<template>
  <NuxtLink
    :to="`/blog/${post.slug}`"
    class="group bg-white rounded-2xl border border-gray-200 overflow-hidden hover:shadow-lg hover:border-primary-200 transition-all duration-300 flex flex-col"
  >
    <!-- Image -->
    <div class="relative aspect-video overflow-hidden bg-gray-100">
      <img
        :src="post.image"
        :alt="post.title"
        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-500"
        loading="lazy"
      />
      <span class="absolute top-3 left-3 px-2.5 py-1 rounded-full text-xs font-semibold bg-white/90 text-gray-700 backdrop-blur-sm">
        {{ post.category }}
      </span>
    </div>

    <!-- Content -->
    <div class="p-5 flex flex-col flex-1">
      <!-- Meta -->
      <div class="flex items-center gap-3 mb-3 text-xs text-gray-500">
        <span>{{ formatDate(post.date) }}</span>
        <span class="w-1 h-1 rounded-full bg-gray-300" />
        <span>{{ post.readTime }}</span>
      </div>

      <h3 class="font-bold text-gray-900 mb-2 group-hover:text-primary-600 transition-colors line-clamp-2">
        {{ post.title }}
      </h3>

      <p class="text-sm text-gray-600 leading-relaxed mb-4 line-clamp-2 flex-1">
        {{ post.excerpt }}
      </p>

      <!-- Author -->
      <div class="flex items-center gap-3 mt-auto pt-3 border-t border-gray-100">
        <img
          :src="post.authorImage"
          :alt="post.author"
          class="w-8 h-8 rounded-full object-cover"
          loading="lazy"
        />
        <span class="text-sm font-medium text-gray-700">{{ post.author }}</span>
      </div>
    </div>
  </NuxtLink>
</template>