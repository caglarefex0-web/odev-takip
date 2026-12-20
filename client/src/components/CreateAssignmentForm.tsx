import { useRef, useState, type FormEvent } from 'react'
import { api, ApiError } from '../api'
import { toLocalInputValue } from '../due'
import type { Assignment } from '../types'

const MAX_BYTES = 10 * 1024 * 1024
const ACCEPT = '.pdf,.doc,.docx,.ppt,.pptx,.xls,.xlsx,.txt,.zip,.rar,.png,.jpg,.jpeg,.gif,.webp'

function defaultDue() {
  // Varsayılan: bir hafta sonra 23:59
  const d = new Date()
  d.setDate(d.getDate() + 7)
  d.setHours(23, 59, 0, 0)
  return toLocalInputValue(d)
}

export default function CreateAssignmentForm({
  classId,
  onCreated,
}: {
  classId: number
  onCreated: (a: Assignment) => void
}) {
  const [open, setOpen] = useState(false)
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [dueAt, setDueAt] = useState(defaultDue)
  const [file, setFile] = useState<File | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const fileInput = useRef<HTMLInputElement>(null)

  function reset() {
    setTitle('')
    setDescription('')
    setDueAt(defaultDue())
    setFile(null)
    if (fileInput.current) fileInput.current.value = ''
    setError(null)
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)

    if (title.trim().length < 2) return setError('Ödev başlığı en az 2 karakter olmalı.')
    if (!dueAt) return setError('Son teslim tarihini seçin.')
    const due = new Date(dueAt)
    if (Number.isNaN(due.getTime())) return setError('Geçerli bir tarih seçin.')
    if (due <= new Date()) return setError('Son teslim tarihi ileri bir tarih olmalı.')
    if (file && file.size > MAX_BYTES) return setError('Dosya en fazla 10 MB olabilir.')

    const body = new FormData()
    body.append('title', title)
    if (description.trim()) body.append('description', description)
    body.append('dueAt', due.toISOString())
    if (file) body.append('file', file)

    setSubmitting(true)
    try {
      const created = await api<Assignment>(`/classes/${classId}/assignments`, { method: 'POST', body })
      onCreated(created)
      reset()
      setOpen(false)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Ödev oluşturulamadı.')
    } finally {
      setSubmitting(false)
    }
  }

  if (!open) {
    return (
      <div>
        <button className="btn btn-primary" onClick={() => setOpen(true)}>
          + Yeni ödev ver
        </button>
      </div>
    )
  }

  return (
    <form className="card stack-sm" onSubmit={handleSubmit} noValidate>
      <h2>Yeni ödev</h2>
      {error && <div className="alert alert-error">{error}</div>}

      <label className="field">
        <span>Başlık</span>
        <input
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Örn. Türev konu tekrarı"
          maxLength={200}
          autoFocus
        />
      </label>

      <label className="field">
        <span>Açıklama (isteğe bağlı)</span>
        <textarea
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={4}
          maxLength={5000}
          placeholder="Ödevde ne yapılacak, nasıl teslim edilecek…"
        />
      </label>

      <label className="field">
        <span>Son teslim tarihi</span>
        <input
          type="datetime-local"
          value={dueAt}
          min={toLocalInputValue(new Date())}
          onChange={(e) => setDueAt(e.target.value)}
        />
      </label>

      <label className="field">
        <span>Ek dosya (isteğe bağlı, en fazla 10 MB)</span>
        <input
          ref={fileInput}
          type="file"
          accept={ACCEPT}
          onChange={(e) => setFile(e.target.files?.[0] ?? null)}
        />
      </label>

      <div className="row">
        <button className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Kaydediliyor…' : 'Ödevi yayınla'}
        </button>
        <button
          type="button"
          className="btn btn-ghost"
          onClick={() => {
            reset()
            setOpen(false)
          }}
        >
          Vazgeç
        </button>
      </div>
    </form>
  )
}
