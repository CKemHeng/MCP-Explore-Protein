import { products } from '../../data/products'
import { API_BASE } from '../utils/api'

interface CartItem {
  productSlug: string
  quantity: number
}

const LEGACY_CART_KEY = 'cart_items'
const GUEST_CART_KEY = 'cart_items_guest'

const cartItems = ref<CartItem[]>([])
const loaded = ref(false)
let activeCartKey: string | null = null

export function useCart() {
  const { isAuthenticated, username, authFetch } = useAuth()

  function getCartKey() {
    if (isAuthenticated.value && username.value) {
      return `cart_items_user_${username.value.toLowerCase()}`
    }

    return GUEST_CART_KEY
  }

  function normalizeItems(items: CartItem[]) {
    const merged = new Map<string, number>()

    for (const item of items) {
      if (!item.productSlug || item.quantity <= 0) continue

      const currentQuantity = merged.get(item.productSlug) ?? 0
      merged.set(item.productSlug, Math.min(currentQuantity + item.quantity, 999))
    }

    return Array.from(merged.entries()).map(([productSlug, quantity]) => ({
      productSlug,
      quantity
    }))
  }

  function readCart(key: string) {
    if (!import.meta.client) return []

    try {
      const parsed = JSON.parse(localStorage.getItem(key) ?? '[]')
      return normalizeItems(Array.isArray(parsed) ? parsed : [])
    } catch {
      return []
    }
  }

  function writeCart(key: string, items: CartItem[]) {
    if (import.meta.client) {
      localStorage.setItem(key, JSON.stringify(normalizeItems(items)))
    }
  }

  function migrateLegacyCart() {
    if (!import.meta.client || localStorage.getItem(GUEST_CART_KEY)) return

    const legacyCart = localStorage.getItem(LEGACY_CART_KEY)
    if (legacyCart) {
      localStorage.setItem(GUEST_CART_KEY, legacyCart)
      localStorage.removeItem(LEGACY_CART_KEY)
    }
  }

  function loadLocal() {
    if (!import.meta.client) return

    migrateLegacyCart()

    const cartKey = getCartKey()
    if (loaded.value && activeCartKey === cartKey) return

    if (loaded.value && activeCartKey) {
      writeCart(activeCartKey, cartItems.value)
    }

    cartItems.value = readCart(cartKey)
    activeCartKey = cartKey
    loaded.value = true
  }

  function saveLocal() {
    if (!import.meta.client) return

    const cartKey = activeCartKey ?? getCartKey()
    writeCart(cartKey, cartItems.value)
    activeCartKey = cartKey
  }

  async function persistItem(productSlug: string, quantity: number) {
    if (!isAuthenticated.value) return

    await authFetch<CartItem[]>(`${API_BASE}/cart/items`, {
      method: 'PUT',
      body: { productSlug, quantity }
    })
  }

  async function addItem(productSlug: string, quantity = 1) {
    loadLocal()

    const item = cartItems.value.find(i => i.productSlug === productSlug)
    if (item) {
      item.quantity = Math.min(item.quantity + quantity, 999)
      await persistItem(productSlug, item.quantity)
    } else {
      cartItems.value.push({ productSlug, quantity })
      await persistItem(productSlug, quantity)
    }

    saveLocal()
  }

  async function setQuantity(productSlug: string, quantity: number) {
    loadLocal()

    if (quantity <= 0) {
      await removeItem(productSlug)
      return
    }

    const item = cartItems.value.find(i => i.productSlug === productSlug)
    if (item) {
      item.quantity = Math.min(quantity, 999)
    }

    await persistItem(productSlug, Math.min(quantity, 999))
    saveLocal()
  }

  async function removeItem(productSlug: string) {
    loadLocal()
    cartItems.value = cartItems.value.filter(i => i.productSlug !== productSlug)
    saveLocal()

    if (isAuthenticated.value) {
      await authFetch<CartItem[]>(`${API_BASE}/cart/items/${encodeURIComponent(productSlug)}`, {
        method: 'DELETE'
      })
    }
  }

  async function clearCart() {
    loadLocal()
    cartItems.value = []
    saveLocal()

    if (isAuthenticated.value) {
      await authFetch<CartItem[]>(`${API_BASE}/cart/sync`, {
        method: 'POST',
        body: { items: [] }
      })
    }
  }

  async function syncWithServer() {
    if (!isAuthenticated.value) return

    migrateLegacyCart()

    const userCartKey = getCartKey()
    const currentMemoryItems =
      activeCartKey === GUEST_CART_KEY || activeCartKey === userCartKey ? cartItems.value : []
    const localItems = normalizeItems([
      ...readCart(userCartKey),
      ...readCart(GUEST_CART_KEY),
      ...currentMemoryItems
    ])

    const serverItems = await authFetch<CartItem[]>(`${API_BASE}/cart`)
    const mergedItems = normalizeItems([...serverItems, ...localItems])

    const syncedItems = await authFetch<CartItem[]>(`${API_BASE}/cart/sync`, {
      method: 'POST',
      body: { items: mergedItems }
    })

    cartItems.value = normalizeItems(syncedItems)
    activeCartKey = userCartKey
    loaded.value = true

    writeCart(userCartKey, cartItems.value)
    writeCart(GUEST_CART_KEY, [])
  }

  const detailedItems = computed(() => {
    loadLocal()
    return cartItems.value
      .map(item => ({
        ...item,
        product: products.find(product => product.slug === item.productSlug)
      }))
      .filter(item => item.product)
  })

  const itemCount = computed(() => {
    loadLocal()
    return cartItems.value.reduce((total, item) => total + item.quantity, 0)
  })

  const subtotal = computed(() =>
    detailedItems.value.reduce((total, item) => total + item.product!.price * item.quantity, 0)
  )

  loadLocal()

  return {
    items: readonly(cartItems),
    detailedItems,
    itemCount,
    subtotal,
    addItem,
    setQuantity,
    removeItem,
    clearCart,
    syncWithServer
  }
}
