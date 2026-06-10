import { createContext, useContext, useState, useEffect } from 'react'
import { bookingService } from '../services/bookingService'
import { useAuth } from './AuthContext'

const CartContext = createContext(null)

export const CartProvider = ({ children }) => {
  const { token } = useAuth()
  const [cart, setCart]       = useState(null)
  const [cartCount, setCartCount] = useState(0)
  const [loading, setLoading] = useState(false)

  const fetchCart = async () => {
    if (!token) return
    try {
      setLoading(true)
      const res = await bookingService.getCart()
      setCart(res.data)
      setCartCount(res.data?.items?.length || 0)
    } catch { /* silent */ }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchCart() }, [token])

  const addToCart = async (item) => {
    const res = await bookingService.addToCart(item)
    setCart(res.data)
    setCartCount(res.data?.items?.length || 0)
    return res.data
  }

  const removeFromCart = async (itemId) => {
    const res = await bookingService.removeFromCart(itemId)
    setCart(res.data)
    setCartCount(res.data?.items?.length || 0)
  }

  const clearCart = async () => {
    await bookingService.clearCart()
    setCart(null)
    setCartCount(0)
  }

  const refreshCart = () => fetchCart()

  return (
    <CartContext.Provider value={{ cart, cartCount, loading, addToCart, removeFromCart, clearCart, refreshCart }}>
      {children}
    </CartContext.Provider>
  )
}

export const useCart = () => {
  const ctx = useContext(CartContext)
  if (!ctx) throw new Error('useCart must be used within CartProvider')
  return ctx
}
