import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Прокс API запити на backend
      '/api': {
        target: 'http://localhost:5099',
        changeOrigin: true,
        secure: false
      }
    }
  }
})
