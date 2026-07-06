<script setup lang="ts">
useHead({
  title: 'Contact Us - ProFuel Nutrition',
})

const form = ref({
  name: '',
  email: '',
  subject: '',
  message: ''
})

const submitted = ref(false)

function handleSubmit() {
  submitted.value = true
}
</script>

<template>
  <div>
    <!-- Header -->
    <section class="bg-gradient-to-br from-primary-700 to-primary-800 text-white py-16">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center">
        <h1 class="text-4xl font-extrabold mb-3">Contact Us</h1>
        <p class="text-primary-100 text-lg max-w-xl mx-auto">Got questions? We're here to help with anything you need.</p>
      </div>
    </section>

    <!-- Contact Section -->
    <section class="py-16 bg-gray-50">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="grid lg:grid-cols-3 gap-12">
          <!-- Contact Info -->
          <div class="lg:col-span-1 space-y-8">
            <div class="bg-white rounded-2xl p-6 border border-gray-200">
              <div class="w-12 h-12 bg-primary-100 rounded-xl flex items-center justify-center mb-4">
                <svg class="h-6 w-6 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                </svg>
              </div>
              <h3 class="font-semibold text-gray-900 mb-1">Email Us</h3>
              <p class="text-gray-600 text-sm mb-2">support@profuel.com</p>
              <p class="text-gray-500 text-xs">We respond within 24 hours</p>
            </div>

            <div class="bg-white rounded-2xl p-6 border border-gray-200">
              <div class="w-12 h-12 bg-primary-100 rounded-xl flex items-center justify-center mb-4">
                <svg class="h-6 w-6 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 5a2 2 0 012-2h3.28a1 1 0 01.948.684l1.498 4.493a1 1 0 01-.502 1.21l-2.257 1.13a11.042 11.042 0 005.516 5.516l1.13-2.257a1 1 0 011.21-.502l4.493 1.498a1 1 0 01.684.949V19a2 2 0 01-2 2h-1C9.716 21 3 14.284 3 6V5z" />
                </svg>
              </div>
              <h3 class="font-semibold text-gray-900 mb-1">Call Us</h3>
              <p class="text-gray-600 text-sm mb-2">1-800-PRO-FUEL</p>
              <p class="text-gray-500 text-xs">Mon-Fri, 9am-6pm EST</p>
            </div>

            <div class="bg-white rounded-2xl p-6 border border-gray-200">
              <div class="w-12 h-12 bg-primary-100 rounded-xl flex items-center justify-center mb-4">
                <svg class="h-6 w-6 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
                </svg>
              </div>
              <h3 class="font-semibold text-gray-900 mb-1">Visit Us</h3>
              <p class="text-gray-600 text-sm mb-2">123 Nutrition Blvd, Suite 100<br>Fitness City, FC 90210</p>
              <p class="text-gray-500 text-xs">By appointment only</p>
            </div>

            <!-- Social -->
            <div>
              <h3 class="font-semibold text-gray-900 mb-3 pl-1">Follow Us</h3>
              <div class="flex gap-2">
                <a href="#" class="p-3 rounded-xl bg-white border border-gray-200 text-gray-500 hover:bg-primary-50 hover:text-primary-600 hover:border-primary-200 transition-colors" aria-label="Twitter">
                  <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 24 24"><path d="M18.244 2.25h3.308l-7.227 8.26 8.502 11.24H16.17l-5.214-6.817L4.99 21.75H1.68l7.73-8.835L1.254 2.25H8.08l4.713 6.231zm-1.161 17.52h1.833L7.084 4.126H5.117z"/></svg>
                </a>
                <a href="#" class="p-3 rounded-xl bg-white border border-gray-200 text-gray-500 hover:bg-primary-50 hover:text-primary-600 hover:border-primary-200 transition-colors" aria-label="Facebook">
                  <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 24 24"><path d="M24 12.073c0-6.627-5.373-12-12-12s-12 5.373-12 12c0 5.99 4.388 10.954 10.125 11.854v-8.385H7.078v-3.47h3.047V9.43c0-3.007 1.792-4.669 4.533-4.669 1.312 0 2.686.235 2.686.235v2.953H15.83c-1.491 0-1.956.925-1.956 1.874v2.25h3.328l-.532 3.47h-2.796v8.385C19.612 23.027 24 18.062 24 12.073z"/></svg>
                </a>
                <a href="#" class="p-3 rounded-xl bg-white border border-gray-200 text-gray-500 hover:bg-primary-50 hover:text-primary-600 hover:border-primary-200 transition-colors" aria-label="Instagram">
                  <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 24 24"><path d="M12 2.163c3.204 0 3.584.012 4.85.07 3.252.148 4.771 1.691 4.919 4.919.058 1.265.069 1.645.069 4.849 0 3.205-.012 3.584-.069 4.849-.149 3.225-1.664 4.771-4.919 4.919-1.266.058-1.644.07-4.85.07-3.204 0-3.584-.012-4.849-.07-3.26-.149-4.771-1.699-4.919-4.92-.058-1.265-.07-1.644-.07-4.849 0-3.204.013-3.583.07-4.849.149-3.227 1.664-4.771 4.919-4.919 1.266-.057 1.645-.069 4.849-.069zM12 0C8.741 0 8.333.014 7.053.072 2.695.272.273 2.69.073 7.052.014 8.333 0 8.741 0 12c0 3.259.014 3.668.072 4.948.2 4.358 2.618 6.78 6.98 6.98C8.333 23.986 8.741 24 12 24c3.259 0 3.668-.014 4.948-.072 4.354-.2 6.782-2.618 6.979-6.98.059-1.28.073-1.689.073-4.948 0-3.259-.014-3.667-.072-4.947-.196-4.354-2.617-6.78-6.979-6.98C15.668.014 15.259 0 12 0zm0 5.838a6.162 6.162 0 100 12.324 6.162 6.162 0 000-12.324zM12 16a4 4 0 110-8 4 4 0 010 8zm6.406-11.845a1.44 1.44 0 100 2.881 1.44 1.44 0 000-2.881z"/></svg>
                </a>
              </div>
            </div>
          </div>

          <!-- Form -->
          <div class="lg:col-span-2">
            <div class="bg-white rounded-2xl border border-gray-200 p-8">
              <h2 class="text-2xl font-bold text-gray-900 mb-6">Send Us a Message</h2>

              <div v-if="submitted" class="text-center py-12">
                <div class="w-16 h-16 bg-primary-100 rounded-full flex items-center justify-center mx-auto mb-4">
                  <svg class="h-8 w-8 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                  </svg>
                </div>
                <h3 class="text-xl font-bold text-gray-900 mb-2">Message Sent!</h3>
                <p class="text-gray-600">Thank you for reaching out. We'll get back to you within 24 hours.</p>
              </div>

              <form v-else class="space-y-6" @submit.prevent="handleSubmit">
                <div class="grid sm:grid-cols-2 gap-6">
                  <div>
                    <label for="name" class="block text-sm font-medium text-gray-700 mb-1.5">Name</label>
                    <input
                      id="name"
                      v-model="form.name"
                      type="text"
                      required
                      placeholder="Your name"
                      class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100 transition-colors"
                    />
                  </div>
                  <div>
                    <label for="email" class="block text-sm font-medium text-gray-700 mb-1.5">Email</label>
                    <input
                      id="email"
                      v-model="form.email"
                      type="email"
                      required
                      placeholder="you@example.com"
                      class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100 transition-colors"
                    />
                  </div>
                </div>
                <div>
                  <label for="subject" class="block text-sm font-medium text-gray-700 mb-1.5">Subject</label>
                  <select
                    id="subject"
                    v-model="form.subject"
                    required
                    class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm bg-white focus:outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100 transition-colors"
                  >
                    <option value="" disabled>Select a topic</option>
                    <option>Product Question</option>
                    <option>Order Support</option>
                    <option>Wholesale Inquiry</option>
                    <option>Partnership</option>
                    <option>Other</option>
                  </select>
                </div>
                <div>
                  <label for="message" class="block text-sm font-medium text-gray-700 mb-1.5">Message</label>
                  <textarea
                    id="message"
                    v-model="form.message"
                    rows="5"
                    required
                    placeholder="How can we help you?"
                    class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100 transition-colors resize-none"
                  />
                </div>
                <button
                  type="submit"
                  class="w-full rounded-xl bg-primary-600 px-6 py-4 font-bold text-white hover:bg-primary-700 transition-colors shadow-lg shadow-primary-200"
                >
                  Send Message
                </button>
              </form>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- FAQ -->
    <section class="py-16 bg-white">
      <div class="mx-auto max-w-3xl px-4 sm:px-6 lg:px-8">
        <h2 class="text-2xl font-extrabold text-gray-900 text-center mb-10">Frequently Asked Questions</h2>
        <div class="space-y-4">
          <details class="group border border-gray-200 rounded-xl">
            <summary class="flex items-center justify-between cursor-pointer p-5 font-medium text-gray-900 group-open:text-primary-600">
              What's your shipping policy?
              <svg class="h-5 w-5 text-gray-400 group-open:rotate-180 transition-transform" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
              </svg>
            </summary>
            <p class="px-5 pb-5 text-sm text-gray-600">Free shipping on all orders over $50. Standard delivery takes 3-5 business days. Express shipping (1-2 business days) is available for an additional fee.</p>
          </details>
          <details class="group border border-gray-200 rounded-xl">
            <summary class="flex items-center justify-between cursor-pointer p-5 font-medium text-gray-900 group-open:text-primary-600">
              Can I return a product?
              <svg class="h-5 w-5 text-gray-400 group-open:rotate-180 transition-transform" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
              </svg>
            </summary>
            <p class="px-5 pb-5 text-sm text-gray-600">Yes! We offer a 30-day money-back guarantee. If you're not satisfied with your purchase, return the unused portion for a full refund — no questions asked.</p>
          </details>
          <details class="group border border-gray-200 rounded-xl">
            <summary class="flex items-center justify-between cursor-pointer p-5 font-medium text-gray-900 group-open:text-primary-600">
              Are your products third-party tested?
              <svg class="h-5 w-5 text-gray-400 group-open:rotate-180 transition-transform" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
              </svg>
            </summary>
            <p class="px-5 pb-5 text-sm text-gray-600">Absolutely. Every ProFuel batch undergoes rigorous independent testing for purity, potency, and safety. You can view the certificate of analysis for any product on its product page.</p>
          </details>
        </div>
      </div>
    </section>
  </div>
</template>