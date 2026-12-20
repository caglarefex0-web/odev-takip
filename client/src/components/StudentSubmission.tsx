import { useEffect, useRef, useState, type FormEvent } from 'react'
import { api, ApiError } from '../api'
import { formatDate } from '../due'
import type { Assignment, MySubmission } from '../types'

const MAX_BYTES = 10 * 1024 * 1024
const ACCEPT = '.pdf,.doc,.docx,.ppt,.pptx,.xls,.xlsx,.txt,.zip,.rar,.png,.jpg,.jpeg,.gif,.webp'

export default function StudentSubmission({
  assignment,
  onChange,
}: {
  assignment: Assignment
  onChange?: () => void
}) {
  const [submission, setSubmission] = useState<MySubmission | null | undefined>(undefined)
  const [editing, setEditing] = useState(false)
  const [file, setFile] = useState<File | null>(null)
  const [note, setNote] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)
  const fileInput = useRef<HTMLInputElement>(null)

  useEffect(() => {
    api<MySubmission | undefined>(`/assignments/${assignment.id}/my-submission`)
      .then((s) => setSubmission(s ?? null))
      .catch(() => setSubmission(null))
  }, [assignment.id])

  const overdue = new Date(assignment.dueAt) < new Date()

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    if (!file) return setError('Teslim için bir dosya seçin.')
    if (file.size > MAX_BYTES) return setError('Dosya en fazla 10 MB olabilir.')

    const body = new FormData()
    body.append('file', file)
    if (note.trim()) body.append('note', note)

    setBusy(true)
    try {
      const saved = await api<MySubmission>(`/assignments/${assignment.id}/submission`, { method: 'POST', body })
      setSubmission(saved)
      setEditing(false)
      setFile(null)
      setNote('')
      onChange?.()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Teslim edilemedi.')
    } finally {
      setBusy(false)
    }
  }

  async function handleWithdraw() {
    if (!confirm('Teslimi geri almak istediğinize emin misiniz? Yüklediğiniz dosya silinir.')) return
    setBusy(true)
    try {
      await api<void>(`/assignments/${assignment.id}/submission`, { method: 'DELETE' })
      setSubmission(null)
      onChange?.()
    } catch (err) {
      alert(err instanceof ApiError ? err.message : 'Teslim geri alınamadı.')
    } finally {
      setBusy(false)
    }
  }

  if (submission === undefined) return <p className="muted">Yükleniyor…</p>

  const showForm = submission === null || editing

  return (
    <div className="stack-sm">
      {submission && (
        <div className={`card stack-sm submission-card ${submission.isLate ? 'is-late' : 'is-ok'}`}>
          <div className="row space-between">
            <strong>{submission.isLate ? '✓ Geç teslim edildi' : '✓ Teslim edildi'}</strong>
            <span className="small muted">{formatDate(submission.submittedAt)}</span>
          </div>
          <a className="attachment" href={`/api/submissions/${submission.id}/file`}>
            📄 {submission.fileName}
          </a>
          {submission.note && <p className="small description">Notunuz: {submission.note}</p>}

          {submission.grade !== null ? (
            <div className="grade-box">
              <div>
                <span className="small muted">Not</span>
                <div className="grade">{submission.grade}</div>
              </div>
              {submission.feedback && <p className="description">{submission.feedback}</p>}
            </div>
          ) : (
            !editing && (
              <div className="row">
                <button className="btn btn-ghost" onClick={() => setEditing(true)} disabled={busy}>
                  Dosyayı değiştir
                </button>
                <button className="btn btn-danger" onClick={handleWithdraw} disabled={busy}>
                  Teslimi geri al
                </button>
              </div>
            )
          )}
        </div>
      )}

      {showForm && (
        <form className="card stack-sm" onSubmit={handleSubmit} noValidate>
          {overdue && (
            <div className="alert alert-warning">
              Son teslim tarihi geçti. Yine de teslim edebilirsiniz, ancak teslim "geç" olarak işaretlenir.
            </div>
          )}
          {error && <div className="alert alert-error">{error}</div>}

          <label className="field">
            <span>{submission ? 'Yeni dosya' : 'Ödev dosyanız'} (en fazla 10 MB)</span>
            <input
              ref={fileInput}
              type="file"
              accept={ACCEPT}
              onChange={(e) => setFile(e.target.files?.[0] ?? null)}
            />
          </label>

          <label className="field">
            <span>Öğretmene not (isteğe bağlı)</span>
            <textarea value={note} onChange={(e) => setNote(e.target.value)} rows={2} maxLength={1000} />
          </label>

          <div className="row">
            <button className="btn btn-primary" disabled={busy}>
              {busy ? 'Yükleniyor…' : submission ? 'Yeniden teslim et' : 'Teslim et'}
            </button>
            {editing && (
              <button type="button" className="btn btn-ghost" onClick={() => setEditing(false)}>
                Vazgeç
              </button>
            )}
          </div>
        </form>
      )}
    </div>
  )
}
