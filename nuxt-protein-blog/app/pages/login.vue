<script setup lang="ts">
definePageMeta({
  title: 'Login - ProFuel'
})

const { isAuthenticated, login, register, requestOtp, verifyOtp } = useAuth()
const router = useRouter()

// Redirect if already logged in
if (import.meta.client && isAuthenticated.value) {
  router.push('/')
}

const isRegistering = ref(false)
const isOtpMode = ref(false)
const otpSent = ref(false)
const devOtpCode = ref('')
const errorMsg = ref('')
const loading = ref(false)

// Form fields
const username = ref('')
const email = ref('')
const password = ref('')
const otpCode = ref('')

function toggleMode() {
  isRegistering.value = !isRegistering.value
  isOtpMode.value = false
  otpSent.value = false
  devOtpCode.value = ''
  errorMsg.value = ''
}

function toggleOtpMode() {
  isOtpMode.value = !isOtpMode.value
  isRegistering.value = false
  otpSent.value = false
  otpCode.value = ''
  devOtpCode.value = ''
  errorMsg.value = ''
}

async function handleSubmit() {
  errorMsg.value = ''
  loading.value = true

  try {
    if (isRegistering.value) {
      await register(username.value, email.value, password.value)
    } else if (isOtpMode.value) {
      if (!otpSent.value) {
        const res = await requestOtp(username.value)
        if (!res.success) {
          throw new Error(res.message || 'Could not request OTP')
        }
        otpSent.value = true
        devOtpCode.value = res.devOtpCode ?? ''
        return
      }

      await verifyOtp(username.value, otpCode.value)
    } else {
      await login(username.value, password.value)
    }
    router.push('/')
  } catch (err: any) {
    errorMsg.value = err.message || 'Something went wrong'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="min-h-[80vh] flex items-center justify-center px-4 py-16">
    <div class="w-full max-w-md">
      <div class="text-center mb-8">
        <h1 class="text-3xl font-extrabold text-gray-900">
          {{ isRegistering ? 'Create Account' : isOtpMode ? 'Login with OTP' : 'Welcome Back' }}
        </h1>
        <p class="text-gray-600 mt-2">
          {{ isRegistering ? 'Join ProFuel and start your fitness journey.' : isOtpMode ? 'Use a one-time code for your account.' : 'Sign in to your ProFuel account.' }}
        </p>
      </div>

      <div class="bg-white rounded-2xl shadow-lg border border-gray-100 p-8">
        <!-- Error -->
        <div
          v-if="errorMsg"
          class="mb-6 p-4 bg-red-50 border border-red-200 rounded-xl text-sm text-red-700"
        >
          {{ errorMsg }}
        </div>

        <form @submit.prevent="handleSubmit" class="space-y-5">
          <div>
            <label for="username" class="block text-sm font-medium text-gray-700 mb-1.5">
              {{ isRegistering ? 'Username' : 'Username or Email' }}
            </label>
            <input
              id="username"
              v-model="username"
              type="text"
              required
              :placeholder="isRegistering ? 'Choose a username' : 'Enter your username or email'"
              class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:border-primary-500 focus:ring-2 focus:ring-primary-200 outline-none transition-colors"
            />
          </div>

          <div v-if="isRegistering">
            <label for="email" class="block text-sm font-medium text-gray-700 mb-1.5">
              Email
            </label>
            <input
              id="email"
              v-model="email"
              type="email"
              required
              placeholder="Enter your email"
              class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:border-primary-500 focus:ring-2 focus:ring-primary-200 outline-none transition-colors"
            />
          </div>

          <div v-if="!isOtpMode">
            <label for="password" class="block text-sm font-medium text-gray-700 mb-1.5">
              Password
            </label>
            <input
              id="password"
              v-model="password"
              type="password"
              required
              minlength="6"
              placeholder="Enter your password"
              class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:border-primary-500 focus:ring-2 focus:ring-primary-200 outline-none transition-colors"
            />
          </div>

          <div v-if="isOtpMode && otpSent">
            <label for="otpCode" class="block text-sm font-medium text-gray-700 mb-1.5">
              One-time code
            </label>
            <input
              id="otpCode"
              v-model="otpCode"
              type="text"
              inputmode="numeric"
              required
              minlength="6"
              maxlength="6"
              placeholder="Enter 6-digit code"
              class="w-full rounded-xl border border-gray-300 px-4 py-3 text-sm focus:border-primary-500 focus:ring-2 focus:ring-primary-200 outline-none transition-colors"
            />
            <p v-if="devOtpCode" class="mt-2 text-xs text-gray-500">
              Development OTP: <span class="font-semibold text-gray-900">{{ devOtpCode }}</span>
            </p>
          </div>

          <button
            type="submit"
            :disabled="loading"
            class="w-full rounded-xl bg-primary-600 px-6 py-3 text-sm font-semibold text-white hover:bg-primary-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            <span v-if="loading" class="flex items-center justify-center gap-2">
              <svg class="animate-spin h-4 w-4" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
              </svg>
              Processing...
            </span>
            <span v-else>{{ isRegistering ? 'Create Account' : isOtpMode && !otpSent ? 'Send OTP' : isOtpMode ? 'Verify OTP' : 'Sign In' }}</span>
          </button>
        </form>

        <div class="mt-6 flex flex-col items-center gap-3 text-center">
          <button
            @click="toggleMode"
            class="text-sm text-primary-600 hover:text-primary-700 font-medium transition-colors"
          >
            {{ isRegistering ? 'Already have an account? Sign in' : "Don't have an account? Create one" }}
          </button>
          <button
            v-if="!isRegistering"
            @click="toggleOtpMode"
            class="text-sm text-gray-600 hover:text-primary-700 font-medium transition-colors"
          >
            {{ isOtpMode ? 'Use password instead' : 'Login with one-time code' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
