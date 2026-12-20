import { Link } from 'react-router-dom'
import { formatDate } from '../due'
import type { Assignment } from '../types'
import DueBadge from './DueBadge'

/** Öğrenci için kendi durumunu, öğretmen için teslim sayısını gösteren rozet. */
function StatusBadge({ a }: { a: Assignment }) {
  if (a.isOwner) {
    const all = a.studentCount ?? 0
    const done = a.submittedCount ?? 0
    return (
      <span className={`status-chip ${all > 0 && done === all ? 'status-submitted' : 'status-neutral'}`}>
        📥 {done}/{all} teslim
      </span>
    )
  }
  if (a.myGrade !== null) return <span className="status-chip status-graded">🏅 Not: {a.myGrade}</span>
  if (a.mySubmittedAt) {
    const late = new Date(a.mySubmittedAt) > new Date(a.dueAt)
    return late ? (
      <span className="status-chip status-late">✓ Geç teslim</span>
    ) : (
      <span className="status-chip status-submitted">✓ Teslim edildi</span>
    )
  }
  return null
}

export default function AssignmentList({
  items,
  showClass = false,
  emptyText,
}: {
  items: Assignment[]
  showClass?: boolean
  emptyText: string
}) {
  if (items.length === 0) {
    return (
      <div className="card empty">
        <p className="muted">{emptyText}</p>
      </div>
    )
  }

  return (
    <ul className="card list">
      {items.map((a) => {
        const done = !a.isOwner && a.mySubmittedAt !== null
        return (
          <li key={a.id}>
            <Link to={`/odevler/${a.id}`} className="list-item assignment-row">
              <div className="assignment-main">
                <strong>{a.title}</strong>
                <div className="small muted">
                  {showClass && <>{a.className} · </>}
                  Son tarih: {formatDate(a.dueAt)}
                  {a.attachmentFileName && ' · 📎'}
                </div>
              </div>
              <div className="badges">
                <StatusBadge a={a} />
                {/* Teslim eden öğrenciye kalan süre yerine yalnızca durumu göster */}
                {!done && <DueBadge dueAt={a.dueAt} />}
              </div>
            </Link>
          </li>
        )
      })}
    </ul>
  )
}
