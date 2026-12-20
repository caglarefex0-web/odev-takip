import { useEffect, useState, type FormEvent } from 'react'
import { api, ApiError, jsonBody } from '../api'
import { formatDate } from '../due'

type CommentItem = {
  id: number
  authorName: string
  isTeacher: boolean
  isMine: boolean
  canDelete: boolean
  content: string
  createdAt: string
}

export default function Comments({ assignmentId, isTeacher }: { assignmentId: number; isTeacher: boolean }) {
  const [items, setItems] = useState<CommentItem[] | null>(null)
  const [text, setText] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [sending, setSending] = useState(false)

  useEffect(() => {
    api<CommentItem[]>(`/assignments/${assignmentId}/comments`)
      .then(setItems)
      .catch(() => setItems([]))
  }, [assignmentId])

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    const content = text.trim()
    if (!content) return setError('Mesaj boş olamaz.')

    setSending(true)
    try {
      const created = await api<CommentItem>(`/assignments/${assignmentId}/comments`, {
        method: 'POST',
        body: jsonBody({ content }),
      })
      setItems((prev) => [...(prev ?? []), created])
      setText('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Mesaj gönderilemedi.')
    } finally {
      setSending(false)
    }
  }

  async function handleDelete(id: number) {
    if (!confirm('Bu mesaj silinsin mi?')) return
    try {
      await api<void>(`/comments/${id}`, { method: 'DELETE' })
      setItems((prev) => prev?.filter((c) => c.id !== id) ?? null)
    } catch (err) {
      alert(err instanceof ApiError ? err.message : 'Mesaj silinemedi.')
    }
  }

  return (
    <div className="stack-sm">
      <h2>Sorular ve cevaplar</h2>
      <p className="small muted">
        Buradaki mesajları sınıftaki herkes görür.{' '}
        {isTeacher ? 'Öğrencilerin sorularını buradan cevaplayın.' : 'Ödevle ilgili sorunuzu buraya yazın.'}
      </p>

      {items === null ? (
        <p className="muted">Yükleniyor…</p>
      ) : items.length === 0 ? (
        <div className="card empty">
          <p className="muted">Henüz soru yok.</p>
        </div>
      ) : (
        <ul className="comments">
          {items.map((c) => (
            <li key={c.id} className={`comment ${c.isTeacher ? 'from-teacher' : ''} ${c.isMine ? 'mine' : ''}`}>
              <div className="comment-head">
                <strong>{c.authorName}</strong>
                {c.isTeacher && <span className="badge">Öğretmen</span>}
                <span className="small muted">{formatDate(c.createdAt)}</span>
                {c.canDelete && (
                  <button className="link-button small" onClick={() => handleDelete(c.id)} aria-label="Mesajı sil">
                    Sil
                  </button>
                )}
              </div>
              <p className="description">{c.content}</p>
            </li>
          ))}
        </ul>
      )}

      <form className="card stack-sm" onSubmit={handleSubmit} noValidate>
        {error && <div className="alert alert-error">{error}</div>}
        <label className="field">
          <span>{isTeacher ? 'Cevap / duyuru yaz' : 'Soru sor'}</span>
          <textarea
            value={text}
            onChange={(e) => setText(e.target.value)}
            rows={2}
            maxLength={2000}
            placeholder={isTeacher ? 'Örn. Soru 3’te türev kuralını kullanın.' : 'Örn. 4. soruda neyi soruyor?'}
          />
        </label>
        <div className="row">
          <button className="btn btn-primary" disabled={sending}>
            {sending ? 'Gönderiliyor…' : 'Gönder'}
          </button>
        </div>
      </form>
    </div>
  )
}
