import { Link } from 'react-router-dom'
import { formatDate } from '../due'
import type { Assignment } from '../types'
import DueBadge from './DueBadge'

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
      {items.map((a) => (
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
            <DueBadge dueAt={a.dueAt} />
          </Link>
        </li>
      ))}
    </ul>
  )
}
