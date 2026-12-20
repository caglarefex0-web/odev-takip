import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api'
import { useAuth } from '../auth'

// Sunucu ilk açılışta bu demo hesapları oluşturur (server/OdevTakip.Api/Data/DemoSeeder.cs).
const DEMO = {
  teacher: 'ogretmen@odevtakip.demo',
  student: 'ogrenci@odevtakip.demo',
  password: 'Demo1234',
}

export default function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function doLogin(loginEmail: string, loginPassword: string) {
    setError(null)
    setSubmitting(true)
    try {
      await login(loginEmail, loginPassword)
      const from = (location.state as { from?: string } | null)?.from ?? '/'
      navigate(from, { replace: true })
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Giriş yapılamadı.')
    } finally {
      setSubmitting(false)
    }
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    if (!email.trim() || !password) {
      setError('E-posta ve şifre zorunlu.')
      return
    }
    await doLogin(email, password)
  }

  return (
    <div className="auth-page">
      <form className="card auth-card" onSubmit={handleSubmit} noValidate>
        <h1>📚 Ödev Takip</h1>
        <p className="muted">Hesabınıza giriş yapın</p>

        {error && <div className="alert alert-error">{error}</div>}

        <label className="field">
          <span>E-posta</span>
          <input
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </label>

        <label className="field">
          <span>Şifre</span>
          <input
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
        </label>

        <button className="btn btn-primary btn-block" disabled={submitting}>
          {submitting ? 'Giriş yapılıyor…' : 'Giriş yap'}
        </button>

        <p className="center muted">
          Hesabınız yok mu? <Link to="/kayit">Kayıt olun</Link>
        </p>

        <div className="demo-box">
          <p className="small muted center">Demo hesaplarla hızlıca deneyin</p>
          <div className="demo-buttons">
            <button
              type="button"
              className="btn btn-demo"
              disabled={submitting}
              onClick={() => doLogin(DEMO.student, DEMO.password)}
            >
              🎒 Öğrenci giriş
            </button>
            <button
              type="button"
              className="btn btn-demo"
              disabled={submitting}
              onClick={() => doLogin(DEMO.teacher, DEMO.password)}
            >
              👩‍🏫 Öğretmen giriş
            </button>
          </div>
        </div>
      </form>
    </div>
  )
}
