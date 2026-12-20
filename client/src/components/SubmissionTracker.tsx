import { useEffect, useState } from 'react'
import { api, ApiError } from '../api'
import { formatDate } from '../due'
import type { SubmissionStatus, SubmissionsOverview } from '../types'
import GradeForm from './GradeForm'

type Filter = 'all' | 'done' | 'missing'

const statusLabel: Record<SubmissionStatus, string> = {
  submitted: 'Teslim etti',
  late: 'Geç teslim',
  missing: 'Teslim etmedi',
}

export default function SubmissionTracker({ assignmentId }: { assignmentId: number }) {
  const [data, setData] = useState<SubmissionsOverview | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [filter, setFilter] = useState<Filter>('all')
  const [gradingId, setGradingId] = useState<number | null>(null)

  useEffect(() => {
    api<SubmissionsOverview>(`/assignments/${assignmentId}/submissions`)
      .then(setData)
      .catch((e) => setError(e instanceof ApiError ? e.message : 'Teslimler yüklenemedi.'))
  }, [assignmentId])

  if (error) return <div className="alert alert-error">{error}</div>
  if (!data) return <p className="muted">Yükleniyor…</p>

  if (data.studentCount === 0) {
    return (
      <div className="card empty">
        <p>Sınıfta henüz öğrenci yok.</p>
        <p className="muted small">Öğrenciler katılım koduyla sınıfa katıldığında burada görünecek.</p>
      </div>
    )
  }

  const missing = data.studentCount - data.submittedCount
  const percent = Math.round((data.submittedCount / data.studentCount) * 100)
  const rows = data.rows.filter((r) =>
    filter === 'all' ? true : filter === 'missing' ? r.status === 'missing' : r.status !== 'missing',
  )

  return (
    <div className="stack-sm">
      <div className="card stats">
        <div className="stat">
          <span className="stat-value">
            {data.submittedCount}/{data.studentCount}
          </span>
          <span className="small muted">teslim etti</span>
        </div>
        <div className="stat">
          <span className="stat-value text-danger">{missing}</span>
          <span className="small muted">teslim etmedi</span>
        </div>
        <div className="stat">
          <span className="stat-value text-warning">{data.lateCount}</span>
          <span className="small muted">geç teslim</span>
        </div>
        <div className="progress" aria-label={`Yüzde ${percent} teslim edildi`}>
          <div className="progress-bar" style={{ width: `${percent}%` }} />
        </div>
      </div>

      <div className="tabs" role="tablist">
        {(
          [
            ['all', `Tümü (${data.studentCount})`],
            ['done', `Teslim eden (${data.submittedCount})`],
            ['missing', `Teslim etmeyen (${missing})`],
          ] as [Filter, string][]
        ).map(([key, label]) => (
          <button
            key={key}
            role="tab"
            aria-selected={filter === key}
            className={`tab ${filter === key ? 'active' : ''}`}
            onClick={() => setFilter(key)}
          >
            {label}
          </button>
        ))}
      </div>

      {rows.length === 0 ? (
        <div className="card empty">
          <p className="muted">{filter === 'missing' ? 'Herkes teslim etti 🎉' : 'Henüz teslim yok.'}</p>
        </div>
      ) : (
        <ul className="card list">
          {rows.map((r) => (
            <li key={r.studentId} className="submission-item">
              <div className="list-item submission-row">
                <div className="assignment-main">
                  <strong>{r.studentName}</strong>
                  <div className="small muted">
                    {r.submittedAt ? formatDate(r.submittedAt) : r.studentEmail}
                  </div>
                  {r.note && <div className="small description">💬 {r.note}</div>}
                  {r.grade !== null && r.feedback && gradingId !== r.submissionId && (
                    <div className="small description">📝 {r.feedback}</div>
                  )}
                </div>
                <div className="badges">
                  <span className={`status-chip status-${r.status}`}>{statusLabel[r.status]}</span>
                  {r.grade !== null && <span className="status-chip status-graded">🏅 {r.grade}</span>}
                  {r.submissionId && (
                    <>
                      <a className="btn btn-ghost btn-sm" href={`/api/submissions/${r.submissionId}/file`}>
                        📄 İndir
                      </a>
                      {gradingId !== r.submissionId && (
                        <button className="btn btn-ghost btn-sm" onClick={() => setGradingId(r.submissionId)}>
                          {r.grade === null ? '✏️ Notla' : '✏️ Notu düzenle'}
                        </button>
                      )}
                    </>
                  )}
                </div>
              </div>
              {r.submissionId && gradingId === r.submissionId && (
                <GradeForm
                  submissionId={r.submissionId}
                  initialGrade={r.grade}
                  initialFeedback={r.feedback}
                  onCancel={() => setGradingId(null)}
                  onSaved={(grade, feedback) => {
                    setData((d) =>
                      d && {
                        ...d,
                        rows: d.rows.map((x) => (x.studentId === r.studentId ? { ...x, grade, feedback } : x)),
                      },
                    )
                    setGradingId(null)
                  }}
                />
              )}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
