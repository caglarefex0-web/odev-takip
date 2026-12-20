import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  build: {
    // Derlenen site, ASP.NET Core API'nin wwwroot klasörüne yazılır; API siteyi de sunar
    // (tek adres, tek program: http://localhost:5085).
    outDir: '../server/OdevTakip.Api/wwwroot',
    emptyOutDir: true,
  },
  server: {
    port: 5173,
    // Geliştirme sırasında /api istekleri ASP.NET Core API'ye yönlendirilir.
    proxy: {
      '/api': 'http://localhost:5085',
    },
    // Proje OneDrive klasöründe; dosya değişiklikleri bazen kaçırılıyor, bu yüzden düzenli kontrol et.
    watch: { usePolling: true, interval: 300 },
  },
})
