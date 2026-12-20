import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api, ApiError } from '../api'
import type { ClassDetail } from '../types'

export default function ClassPage() {
  const { id } = useParams()
  const [data, setData] = useState<ClassDetail | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [copied, setCopied] = useState(false)

  useEffect(() => {
    setData(null)
    setError(null)
    api<ClassDetail>(`/classes/${id}`)
      .then(setData)
      .catch((e) => setError(e instanceof ApiError && e.status === 404 ? 'Sınıf bulunamadı.' : 'Sınıf yüklenemedi.'))
  }, [id])

  async function copyCode() {
    if (!data?.joinCode) return
    try {
      await navigator.clipboard.writeText(data.joinCode)
      setCopied(true)
      setTimeout(() => setCopied(false), 2000)
    } catch {
      /* panoya erişim yoksa sessizce geç */
    }
  }

  async function removeStudent(studentId: string, name: string) {
    if (!data) return
    if (!confirm(`${name} sınıftan çıkarılsın mı?`)) return
    try {
      await api<void>(`/classes/${data.id}/students/${studentId}`, { method: 'DELETE' })
      setData({
        ...data,
        studentCount: data.studentCount - 1,
        students: data.students.filter((s) => s.id !== studentId),
      })
    } catch (e) {
      alert(e instanceof ApiError ? e.message : 'Öğrenci çıkarılamadı.')
    }
  }

  if (error)
    return (
      <div className="stack">
        <Link to="/">← Sınıflarım</Link>
        <div className="alert alert-error">{error}</div>
      </div>
    )
  if (!data) return <p className="muted">Yükleniyor…</p>

  return (
    <section className="stack">
      <Link to="/">← Sınıflarım</Link>

      <div>
        <h1>{data.name}</h1>
        {data.description && <p className="muted">{data.description}</p>}
        <p className="small muted">
          👩‍🏫 {data.teacherName} · 👥 {data.studentCount} öğrenci
        </p>
      </div>

      {data.isOwner && data.joinCode && (
        <div className="card join-code-card">
          <div>
            <p className="small muted">Öğrencilerinize bu kodu verin:</p>
            <p className="join-code">{data.joinCode}</p>
          </div>
          <button className="btn btn-ghost" onClick={copyCode}>
            {copied ? '✓ Kopyalandı' : 'Kodu kopyala'}
          </button>
        </div>
      )}

      <div>
        <h2>Ödevler</h2>
        <div className="card empty">
          <p className="muted">Ödevler bir sonraki adımda eklenecek.</p>
        </div>
      </div>

      {data.isOwner && (
        <div>
          <h2>Öğrenciler</h2>
          {data.students.length === 0 ? (
            <div className="card empty">
              <p>Henüz katılan öğrenci yok.</p>
              <p className="muted small">Yukarıdaki kodu paylaştığınızda öğrenciler burada görünecek.</p>
            </div>
          ) : (
            <ul className="card list">
              {data.students.map((s) => (
                <li key={s.id} className="list-item">
                  <div>
                    <strong>{s.fullName}</strong>
                    <div className="small muted">{s.email}</div>
                  </div>
                  <button className="btn btn-ghost btn-sm" onClick={() => removeStudent(s.id, s.fullName)}>
                    Çıkar
                  </button>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </section>
  )
}
