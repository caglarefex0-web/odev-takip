import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// /api ile başlayan istekler ASP.NET Core API'ye yönlendirilir.
// Böylece tarayıcı açısından site ve API aynı adreste olur (çerezli giriş sorunsuz çalışır).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5085',
    },
  },
})
