import axios from 'axios'

// Each service has its own axios instance to bypass gateway routing issues
// Vite proxy handles HTTPS cert trust for all targets

const createClient = (baseURL) => {
  const client = axios.create({
    baseURL,
    headers: { 'Content-Type': 'application/json' },
  })

  // Attach JWT token to every request
  client.interceptors.request.use((config) => {
    const token = localStorage.getItem('token')
    if (token) config.headers.Authorization = `Bearer ${token}`
    return config
  })

  // Handle 401 globally
  client.interceptors.response.use(
    (res) => res,
    (err) => {
      if (err.response?.status === 401) {
        localStorage.removeItem('token')
        localStorage.removeItem('user')
        localStorage.removeItem('refreshToken')
        window.location.href = '/login'
      }
      return Promise.reject(err)
    }
  )

  return client
}

// Default gateway client (used for auth/catalog)
const api = createClient('/gateway')

export default api

// Direct service clients (bypass gateway for reliability)
export const identityApi = createClient('/identity')
export const catalogApi  = createClient('/catalog')
export const bookingApi  = createClient('/booking')
export const adminApi    = createClient('/admin')
