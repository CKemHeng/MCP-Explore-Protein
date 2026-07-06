<script setup lang="ts">
import { posts, type BlogPost, getPostBySlug } from '../../../data/posts'

const route = useRoute()
const slug = route.params.slug as string

const post = computed<BlogPost | undefined>(() => getPostBySlug(slug))

const relatedPosts = computed<BlogPost[]>(() =>
  posts.filter(p => p.slug !== slug).slice(0, 3)
)

useHead({
  title: post.value ? `${post.value.title} - ProFuel Blog` : 'Post Not Found',
})

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

function renderContent(content: string): string {
  return content
    .replace(/^### (.+)$/gm, '<h3 class="text-xl font-bold text-gray-900 mt-8 mb-3">$1</h3>')
    .replace(/^## (.+)$/gm, '<h2 class="text-2xl font-extrabold text-gray-900 mt-10 mb-4">$1</h2>')
    .replace(/\*\*(.+?)\*\*/g, '<strong class="font-semibold text-gray-900">$1</strong>')
    .replace(/^- (.+)$/gm, '<li class="flex items-start gap-2 text-gray-700 ml-4"><span class="text-primary-500 mt-1.5">•</span><span>$1</span></li>')
    .replace(/(\d+)\. (.+)$/gm, '<li class="flex items-start gap-2 text-gray-700 ml-4"><span class="font-semibold text-primary-600">$1.</span><span>$2</span></li>')
    .split('\n\n').map(p => {
      const trimmed = p.trim()
      if (trimmed.startsWith('<h') || trimmed.startsWith('<li') || trimmed.startsWith('<strong')) return trimmed
      if (trimmed) return `<p class="text-gray-700 leading-relaxed mb-4">${trimmed.replace(/\n/g, '<br>')}</p>`
      return ''
    }).join('')
}
</script>

<template>
  <div>
    <!-- Not Found -->
    <div v-if="!post" class="py-32 text-center">
      <h1 class="text-3xl font-bold text-gray-900 mb-4">Post Not Found</h1>
      <NuxtLink to="/blog" class="text-primary-600 font-semibold hover:underline">Back to Blog</NuxtLink>
    </div>

    <template v-else>
      <!-- Breadcrumb -->
      <div class="bg-gray-50 border-b border-gray-200">
        <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-3">
          <nav class="flex items-center gap-2 text-sm text-gray-500">
            <NuxtLink to="/" class="hover:text-primary-600 transition-colors">Home</NuxtLink>
            <span>/</span>
            <NuxtLink to="/blog" class="hover:text-primary-600 transition-colors">Blog</NuxtLink>
            <span>/</span>
            <span class="text-gray-900 font-medium truncate">{{ post.title }}</span>
          </nav>
        </div>
      </div>

      <!-- Article -->
      <article class="py-12">
        <div class="mx-auto max-w-4xl px-4 sm:px-6 lg:px-8">
          <!-- Header -->
          <header class="mb-10">
            <div class="flex flex-wrap items-center gap-3 mb-4 text-sm">
              <span class="px-3 py-1 rounded-full text-xs font-semibold bg-primary-100 text-primary-700">
                {{ post.category }}
              </span>
              <span class="text-gray-500">{{ formatDate(post.date) }}</span>
              <span class="w-1 h-1 rounded-full bg-gray-300" />
              <span class="text-gray-500">{{ post.readTime }}</span>
            </div>
            <h1 class="text-3xl sm:text-4xl font-extrabold text-gray-900 mb-6 leading-tight">
              {{ post.title }}
            </h1>
            <div class="flex items-center gap-4">
              <img
                :src="post.authorImage"
                :alt="post.author"
                class="w-12 h-12 rounded-full object-cover"
                loading="lazy"
              />
              <div>
                <p class="font-semibold text-gray-900">{{ post.author }}</p>
                <p class="text-sm text-gray-500">Nutrition Specialist</p>
              </div>
            </div>
          </header>

          <!-- Featured Image -->
          <div class="aspect-video rounded-2xl overflow-hidden bg-gray-100 mb-10">
            <img
              :src="post.image"
              :alt="post.title"
              class="w-full h-full object-cover"
            />
          </div>

          <!-- Content -->
          <div class="prose-custom text-lg" v-html="renderContent(post.content)" />

          <!-- Tags -->
          <div class="mt-10 pt-8 border-t border-gray-200">
            <div class="flex flex-wrap gap-2">
              <span
                v-for="tag in post.tags"
                :key="tag"
                class="px-3 py-1.5 rounded-full text-sm font-medium bg-gray-100 text-gray-600 hover:bg-primary-50 hover:text-primary-700 transition-colors cursor-pointer"
              >
                {{ tag }}
              </span>
            </div>
          </div>

          <!-- Share -->
          <div class="mt-8 flex items-center gap-4">
            <span class="text-sm font-medium text-gray-500">Share:</span>
            <button class="p-2 rounded-lg bg-gray-100 hover:bg-primary-100 text-gray-500 hover:text-primary-600 transition-colors" aria-label="Share on Twitter">
              <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 24 24"><path d="M18.244 2.25h3.308l-7.227 8.26 8.502 11.24H16.17l-5.214-6.817L4.99 21.75H1.68l7.73-8.835L1.254 2.25H8.08l4.713 6.231zm-1.161 17.52h1.833L7.084 4.126H5.117z"/></svg>
            </button>
            <button class="p-2 rounded-lg bg-gray-100 hover:bg-primary-100 text-gray-500 hover:text-primary-600 transition-colors" aria-label="Share on Facebook">
              <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 24 24"><path d="M24 12.073c0-6.627-5.373-12-12-12s-12 5.373-12 12c0 5.99 4.388 10.954 10.125 11.854v-8.385H7.078v-3.47h3.047V9.43c0-3.007 1.792-4.669 4.533-4.669 1.312 0 2.686.235 2.686.235v2.953H15.83c-1.491 0-1.956.925-1.956 1.874v2.25h3.328l-.532 3.47h-2.796v8.385C19.612 23.027 24 18.062 24 12.073z"/></svg>
            </button>
          </div>
        </div>
      </article>

      <!-- Related Posts -->
      <section v-if="relatedPosts.length" class="py-16 bg-gray-50">
        <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <h2 class="text-2xl font-extrabold text-gray-900 mb-8">Related Articles</h2>
          <div class="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
            <BlogCard
              v-for="rp in relatedPosts"
              :key="rp.id"
              :post="rp"
            />
          </div>
        </div>
      </section>
    </template>
  </div>
</template>

<style scoped>
.prose-custom :deep(ul) {
  list-style: none;
  padding-left: 0;
  margin-bottom: 1rem;
}
</style>