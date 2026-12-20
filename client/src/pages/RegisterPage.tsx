import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ApiError } from '../api'
import { useAuth, type Role } from '../auth'

type Errors = Partial<Record<'fullName' | 'email' | 'password' | 'role', string>>

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

function validate(fullName: string, email: string, password: string, role: Role | null): Errors {
  const errors: Errors = {}
  if (fullName.trim().length < 2) errors.fullName = 'Ad soyad en az 2 karakter olmalı.'
  if (!emailPattern.test(email.trim())) errors.email = 'Geçerli bir e-posta adresi girin.'
  if (password.length < 8) errors.password = 'Şifre en az 8 karakter olmalı.'
  else if (!/\d/.test(password)) errors.password = 'Şifre en az bir rakam içermeli.'
  else if (!/[a-zçğıöşü]/.test(password)) errors.password = 'Şifre en az bir küçük harf içermeli.'
  if (!role) errors.role = 'Öğretmen mi öğrenci mi olduğunuzu seçin.'
  return errors
}

export default function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [role, setRole] = useState<Role | null>(null)
  const [errors, setErrors] = useState<Errors>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setFormError(null)
    const v = validate(fullName, email, password, role)
    setErrors(v)
    if (Object.keys(v).length > 0 || !role) return

    setSubmitting(true)
    try {
      await register({ fullName, email, password, role })
      navigate('/', { replace: true })
    } catch (err) {
      if (err instanceof ApiError) {
        const fe: Errors = {}
        for (const [k, msgs] of Object.entries(err.fieldErrors)) {
          if (k in { fullName: 1, email: 1, password: 1, role: 1 }) fe[k as keyof Errors] = msgs[0]
        }
        setErrors(fe)
        if (Object.keys(fe).length === 0) setFormError(err.message)
      } else {
        setFormError('Kayıt yapılamadı.')
      }
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <form className="card auth-card" onSubmit={handleSubmit} noValidate>
        <h1>📚 Ödev Takip</h1>
        <p className="muted">Yeni hesap oluşturun</p>

        {formError && <div className="alert alert-error">{formError}</div>}

        <fieldset className="field">
          <span>Ben bir…</span>
          <div className="role-picker">
            <button
              type="button"
              className={`role-option ${role === 'Teacher' ? 'selected' : ''}`}
              onClick={() => setRole('Teacher')}
              aria-pressed={role === 'Teacher'}
            >
              <span className="role-icon">👩‍🏫</span>
              <strong>Öğretmenim</strong>
              <small>Sınıf açar, ödev veririm</small>
            </button>
            <button
              type="button"
              className={`role-option ${role === 'Student' ? 'selected' : ''}`}
              onClick={() => setRole('Student')}
              aria-pressed={role === 'Student'}
            >
              <span className="role-icon">🎒</span>
              <strong>Öğrenciyim</strong>
              <small>Sınıfa katılır, ödev teslim ederim</small>
            </button>
          </div>
          {errors.role && <small className="field-error">{errors.role}</small>}
        </fieldset>

        <label className="field">
          <span>Ad soyad</span>
          <input
            autoComplete="name"
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            maxLength={100}
          />
          {errors.fullName && <small className="field-error">{errors.fullName}</small>}
        </label>

        <label className="field">
          <span>E-posta</span>
          <input
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
          {errors.email && <small className="field-error">{errors.email}</small>}
        </label>

        <label className="field">
          <span>Şifre</span>
          <input
            type="password"
            autoComplete="new-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          <small className="muted">En az 8 karakter, en az bir harf ve bir rakam.</small>
          {errors.password && <small className="field-error">{errors.password}</small>}
        </label>

        <p className="small muted">
          Kayıt olarak adınız, e-posta adresiniz ve yüklediğiniz ödev dosyalarının yalnızca ödev takibi
          amacıyla saklanmasını kabul etmiş olursunuz (KVKK).
        </p>

        <button className="btn btn-primary btn-block" disabled={submitting}>
          {submitting ? 'Kaydediliyor…' : 'Kayıt ol'}
        </button>

        <p className="center muted">
          Zaten hesabınız var mı? <Link to="/giris">Giriş yapın</Link>
        </p>
      </form>
    </div>
  )
}
