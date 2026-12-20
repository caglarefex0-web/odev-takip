import { useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { api, ApiError, jsonBody } from '../api'
import { useAuth } from '../auth'
import AssignmentList from '../components/AssignmentList'
import type { Assignment, ClassSummary } from '../types'

export default function DashboardPage() {
  const { user } = useAuth()
  const [classes, setClasses] = useState<ClassSummary[] | null>(null)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [upcoming, setUpcoming] = useState<Assignment[] | null>(null)

  useEffect(() => {
    api<ClassSummary[]>('/classes')
      .then(setClasses)
      .catch((e) => setLoadError(e instanceof ApiError ? e.message : 'Sınıflar yüklenemedi.'))
    api<Assignment[]>('/assignments/upcoming')
      .then(setUpcoming)
      .catch(() => setUpcoming([]))
  }, [])

  if (!user) return null
  const isTeacher = user.role === 'Teacher'
  const firstName = user.fullName.split(' ')[0]

  return (
    <section className="stack">
      <div>
        <h1>Merhaba {firstName} 👋</h1>
        <p className="muted">{isTeacher ? 'Sınıflarınız ve ödevleriniz burada.' : 'Katıldığınız sınıflar burada.'}</p>
      </div>

      {upcoming && upcoming.length > 0 && (
        <div>
          <h2>Yaklaşan ödevler</h2>
          <AssignmentList items={upcoming} showClass emptyText="" />
        </div>
      )}

      {isTeacher ? (
        <CreateClassForm onCreated={(c) => setClasses((prev) => [c, ...(prev ?? [])])} />
      ) : (
        <JoinClassForm onJoined={(c) => setClasses((prev) => [c, ...(prev ?? [])])} />
      )}

      <div>
        <h2>Sınıflarım</h2>
        {loadError && <div className="alert alert-error">{loadError}</div>}
        {!classes && !loadError && <p className="muted">Yükleniyor…</p>}
        {classes && classes.length === 0 && (
          <div className="card empty">
            <p>{isTeacher ? 'Henüz bir sınıf açmadınız.' : 'Henüz bir sınıfa katılmadınız.'}</p>
            <p className="muted small">
              {isTeacher
                ? 'Yukarıdan sınıf açın, oluşan kodu öğrencilerinize verin.'
                : 'Öğretmeninizden aldığınız katılım kodunu yukarıya girin.'}
            </p>
          </div>
        )}
        {classes && classes.length > 0 && (
          <div className="grid">
            {classes.map((c) => (
              <Link key={c.id} to={`/siniflar/${c.id}`} className="card class-card">
                <h3>{c.name}</h3>
                {c.description && <p className="muted small clamp">{c.description}</p>}
                <div className="class-meta">
                  {isTeacher ? (
                    <>
                      <span>👥 {c.studentCount} öğrenci</span>
                      <span className="code-chip">Kod: {c.joinCode}</span>
                    </>
                  ) : (
                    <span>👩‍🏫 {c.teacherName}</span>
                  )}
                </div>
              </Link>
            ))}
          </div>
        )}
      </div>
    </section>
  )
}

function CreateClassForm({ onCreated }: { onCreated: (c: ClassSummary) => void }) {
  const [open, setOpen] = useState(false)
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    if (name.trim().length < 2) {
      setError('Sınıf adı en az 2 karakter olmalı.')
      return
    }
    setSubmitting(true)
    try {
      const created = await api<ClassSummary>('/classes', {
        method: 'POST',
        body: jsonBody({ name, description: description || null }),
      })
      onCreated(created)
      setName('')
      setDescription('')
      setOpen(false)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Sınıf oluşturulamadı.')
    } finally {
      setSubmitting(false)
    }
  }

  if (!open) {
    return (
      <div>
        <button className="btn btn-primary" onClick={() => setOpen(true)}>
          + Yeni sınıf aç
        </button>
      </div>
    )
  }

  return (
    <form className="card stack-sm" onSubmit={handleSubmit} noValidate>
      <h2>Yeni sınıf</h2>
      {error && <div className="alert alert-error">{error}</div>}
      <label className="field">
        <span>Sınıf adı</span>
        <input
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="Örn. 10-A Matematik"
          maxLength={100}
          autoFocus
        />
      </label>
      <label className="field">
        <span>Açıklama (isteğe bağlı)</span>
        <textarea
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={2}
          maxLength={500}
        />
      </label>
      <div className="row">
        <button className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Oluşturuluyor…' : 'Sınıfı oluştur'}
        </button>
        <button type="button" className="btn btn-ghost" onClick={() => setOpen(false)}>
          Vazgeç
        </button>
      </div>
    </form>
  )
}

function JoinClassForm({ onJoined }: { onJoined: (c: ClassSummary) => void }) {
  const [code, setCode] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    setSuccess(null)
    const cleaned = code.replace(/[^a-zA-Z0-9]/g, '')
    if (cleaned.length !== 6) {
      setError('Katılım kodu 6 karakter olmalı.')
      return
    }
    setSubmitting(true)
    try {
      const joined = await api<ClassSummary>('/classes/join', { method: 'POST', body: jsonBody({ code: cleaned }) })
      onJoined(joined)
      setSuccess(`'${joined.name}' sınıfına katıldınız.`)
      setCode('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Sınıfa katılınamadı.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form className="card stack-sm" onSubmit={handleSubmit} noValidate>
      <h2>Sınıfa katıl</h2>
      {error && <div className="alert alert-error">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}
      <div className="row">
        <input
          className="code-input"
          value={code}
          onChange={(e) => setCode(e.target.value.toUpperCase())}
          placeholder="Örn. K7M2QX"
          maxLength={8}
          aria-label="Katılım kodu"
          autoCapitalize="characters"
        />
        <button className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Katılınıyor…' : 'Katıl'}
        </button>
      </div>
    </form>
  )
}
