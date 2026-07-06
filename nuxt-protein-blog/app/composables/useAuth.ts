import { API_BASE } from '../utils/api'
import { useCart } from './useCart'

interface AuthState {
  token: string | null
  refreshToken: string | null
  username: string | null
  isAuthenticated: boolean
}

interface AuthResponse {
  success: boolean
  message: string
  token?: string
  accessToken?: string
  refreshToken?: string
  accessTokenExpiresAt?: string
  username?: string
}

function getApiErrorMessage(err: any, fallback = 'Something went wrong') {
  return err?.data?.message
    ?? err?.response?._data?.message
    ?? err?.message
    ?? fallback
}

const state = reactive<AuthState>({
  token: null,
  refreshToken: null,
  username: null,
  isAuthenticated: false
})

export function useAuth() {
  // Restore from localStorage on client
  if (import.meta.client && !state.token) {
    const savedToken = localStorage.getItem('auth_token')
    const savedRefreshToken = localStorage.getItem('auth_refresh_token')
    const savedUsername = localStorage.getItem('auth_username')
    if (savedToken) {
      state.token = savedToken
      state.refreshToken = savedRefreshToken
      state.username = savedUsername
      state.isAuthenticated = true
    }
  }

  function saveSession(res: AuthResponse) {
    const accessToken = res.accessToken ?? res.token
    if (!res.success || !accessToken) {
      throw new Error(res.message || 'Authentication failed')
    }

    state.token = accessToken
    state.refreshToken = res.refreshToken ?? null
    state.username = res.username ?? null
    state.isAuthenticated = true

    if (import.meta.client) {
      localStorage.setItem('auth_token', accessToken)
      localStorage.setItem('auth_username', res.username ?? '')

      if (res.refreshToken) {
        localStorage.setItem('auth_refresh_token', res.refreshToken)
      }
    }
  }

  async function login(usernameOrEmail: string, password: string) {
    try {
      const res = await $fetch<AuthResponse>(
        `${API_BASE}/auth/login`,
        {
          method: 'POST',
          body: { usernameOrEmail, password }
        }
      )

      saveSession(res)
      await syncCartAfterLogin()
    } catch (err: any) {
      throw new Error(getApiErrorMessage(err, 'Invalid username or password.'))
    }
  }

  async function register(username: string, email: string, password: string) {
    try {
      const res = await $fetch<AuthResponse>(
        `${API_BASE}/auth/register`,
        {
          method: 'POST',
          body: { username, email, password }
        }
      )

      saveSession(res)
      await syncCartAfterLogin()
    } catch (err: any) {
      throw new Error(getApiErrorMessage(err, 'Registration failed.'))
    }
  }

  async function refreshSession() {
    if (!state.refreshToken) return false

    try {
      const res = await $fetch<AuthResponse>(`${API_BASE}/auth/refresh`, {
        method: 'POST',
        body: { refreshToken: state.refreshToken }
      })
      saveSession(res)
      return true
    } catch {
      logout(false)
      return false
    }
  }

  async function requestOtp(usernameOrEmail: string) {
    try {
      return await $fetch<{ success: boolean; message: string; devOtpCode?: string }>(
        `${API_BASE}/auth/otp/request`,
        {
          method: 'POST',
          body: { usernameOrEmail }
        }
      )
    } catch (err: any) {
      throw new Error(getApiErrorMessage(err, 'Could not request OTP.'))
    }
  }

  async function verifyOtp(usernameOrEmail: string, code: string) {
    try {
      const res = await $fetch<AuthResponse>(`${API_BASE}/auth/otp/verify`, {
        method: 'POST',
        body: { usernameOrEmail, code }
      })

      saveSession(res)
      await syncCartAfterLogin()
    } catch (err: any) {
      throw new Error(getApiErrorMessage(err, 'Invalid or expired OTP.'))
    }
  }

  async function authFetch<T>(url: string, options: any = {}): Promise<T> {
    if (!state.token) {
      throw new Error('Login required')
    }

    try {
      return await $fetch<T>(url, {
        ...options,
        headers: {
          ...(options.headers ?? {}),
          Authorization: `Bearer ${state.token}`
        }
      })
    } catch (err: any) {
      if (err?.response?.status !== 401 || !(await refreshSession()) || !state.token) {
        throw err
      }

      return await $fetch<T>(url, {
        ...options,
        headers: {
          ...(options.headers ?? {}),
          Authorization: `Bearer ${state.token}`
        }
      })
    }
  }

  async function syncCartAfterLogin() {
    if (import.meta.client) {
      await useCart().syncWithServer()
    }
  }

  function logout(redirect = true) {
    state.token = null
    state.refreshToken = null
    state.username = null
    state.isAuthenticated = false

    if (import.meta.client) {
      localStorage.removeItem('auth_token')
      localStorage.removeItem('auth_refresh_token')
      localStorage.removeItem('auth_username')
    }

    if (redirect) {
      navigateTo('/')
    }
  }

  return {
    ...toRefs(state),
    login,
    register,
    refreshSession,
    requestOtp,
    verifyOtp,
    authFetch,
    logout
  }
}
