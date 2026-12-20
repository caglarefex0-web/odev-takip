import { useState, type FormEvent } from 'react'
import { api, ApiError, jsonBody } from '../api'

type GradeResponse = { submissionId: number; grade: number; feedback: string | null; gradedAt: string }

export default function GradeForm({
  submissionId,
  initialGrade,
  initialFeedback,
  onSaved,
  onCancel,
}: {
  submissionId: number
  initialGrade: number | null
  initialFeedback: string | null
  onSaved: (grade: number, feedback: string | null) => void
  onCancel: () => void
}) {
  const [grade, setGrade] = useState(initialGrade?.toString() ?? '')
  const [feedback, setFeedback] = useState(initialFeedback ?? '')
  const [error, setError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    const value = Number(grade)
    if (grade.trim() === '' || !Number.isInteger(value) || value < 0 || value > 100)
      return setError('Not 0 ile 100 arasında tam sayı olmalı.')

    setSaving(true)
    try {
      const res = await api<GradeResponse>(`/submissions/${submissionId}/grade`, {
        method: 'PUT',
        body: jsonBody({ grade: value, feedback: feedback.trim() || null }),
      })
      onSaved(res.grade, res.feedback)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Not kaydedilemedi.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="grade-form stack-sm" onSubmit={handleSubmit} noValidate>
      {error && <div className="alert alert-error">{error}</div>}
      <div className="row">
        <label className="field grade-input">
          <span>Not (0-100)</span>
          <input
            type="number"
            inputMode="numeric"
            min={0}
            max={100}
            value={grade}
            onChange={(e) => setGrade(e.target.value)}
            autoFocus
          />
        </label>
      </div>
      <label className="field">
        <span>Geri bildirim (isteğe bağlı)</span>
        <textarea value={feedback} onChange={(e) => setFeedback(e.target.value)} rows={2} maxLength={2000} />
      </label>
      <div className="row">
        <button className="btn btn-primary btn-sm" disabled={saving}>
          {saving ? 'Kaydediliyor…' : 'Notu kaydet'}
        </button>
        <button type="button" className="btn btn-ghost btn-sm" onClick={onCancel}>
          Vazgeç
        </button>
      </div>
    </form>
  )
}
