import { useEffect, useState } from 'react'
import './App.css'

type Health = { status: string; database: string; time: string }

function App() {
  const [health, setHealth] = useState<Health | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch('/api/health')
      .then((r) => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`)
        return r.json()
      })
      .then(setHealth)
      .catch((e) => setError(String(e)))
  }, [])

  return (
    <main className="container">
      <h1>Ödev Takip</h1>
      <p>Ödevler tek yerde: herkes görsün, tarihler net olsun, teslim tek yerden yapılsın.</p>
      <section className="card">
        <h2>Sistem durumu</h2>
        {error && <p className="error">API'ye ulaşılamadı: {error}</p>}
        {!error && !health && <p>Kontrol ediliyor…</p>}
        {health && (
          <ul>
            <li>API: {health.status}</li>
            <li>Veritabanı: {health.database}</li>
          </ul>
        )}
      </section>
    </main>
  )
}

export default App
