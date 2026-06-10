import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Use HTTP ports — avoids self-signed cert issues entirely
      // Each service listens on both HTTP and HTTPS

      '/identity': {
        target: 'http://localhost:5284',   // IdentityService HTTP port
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/identity/, '/api'),
      },
      '/catalog': {
        target: 'http://localhost:5142',   // CatalogService HTTP port
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/catalog/, '/api'),
      },
      '/booking': {
        target: 'http://localhost:5100',   // BookingService HTTP port
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/booking/, '/api'),
      },
      '/admin': {
        target: 'http://localhost:5178',   // AdminService HTTP port
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/admin/, '/api'),
      },
      '/gateway': {
        target: 'http://localhost:5217',   // ApiGateway HTTP port
        changeOrigin: true,
      },
    },
  },
})
