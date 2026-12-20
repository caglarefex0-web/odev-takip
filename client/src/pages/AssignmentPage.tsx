import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, ApiError } from '../api'
import Comments from '../components/Comments'
import DueBadge from '../components/DueBadge'
import StudentSubmission from '../components/StudentSubmission'
import SubmissionTracker from '../components/SubmissionTracker'
import { formatDate } from '../due'
import type { Assignment } from '../types'

export default function AssignmentPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [data, setData] = useState<Assignment | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [deleting, setDeleting] = useState(false)

  useEffect(() => {
    setData(null)
    setError(null)
    api<Assignment>(`/assignments/${id}`)
      .then(setData)
      .catch((e) => setError(e instanceof ApiError && e.status === 404 ? 'Ödev bulunamadı.' : 'Ödev yüklenemedi.'))
  }, [id])

  async function handleDelete() {
    if (!data) return
    if (!confirm(`"${data.title}" ödevi silinsin mi? Bu işlem geri alınamaz.`)) return
    setDeleting(true)
    try {
      await api<void>(`/assignments/${data.id}`, { method: 'DELETE' })
      navigate(`/siniflar/${data.classroomId}`, { replace: true })
    } catch (e) {
      alert(e instanceof ApiError ? e.message : 'Ödev silinemedi.')
      setDeleting(false)
    }
  }

  if (error)
    return (
      <div className="stack">
        <Link to="/">← Ana sayfa</Link>
        <div className="alert alert-error">{error}</div>
      </div>
    )
  if (!data) return <p className="muted">Yükleniyor…</p>

  return (
    <section className="stack">
      <Link to={`/siniflar/${data.classroomId}`}>← {data.className}</Link>

      <div className="card stack-sm">
        <div className="assignment-header">
          <h1>{data.title}</h1>
          <DueBadge dueAt={data.dueAt} />
        </div>
        <p className="small muted">
          Son teslim: <strong>{formatDate(data.dueAt)}</strong> · Verilme: {formatDate(data.createdAt)}
        </p>

        {data.description ? (
          <p className="description">{data.description}</p>
        ) : (
          <p className="muted">Açıklama eklenmemiş.</p>
        )}

        {data.attachmentFileName && (
          <a className="attachment" href={`/api/assignments/${data.id}/attachment`}>
            📎 {data.attachmentFileName}
          </a>
        )}

        {data.isOwner && (
          <div className="row">
            <button className="btn btn-danger" onClick={handleDelete} disabled={deleting}>
              {deleting ? 'Siliniyor…' : 'Ödevi sil'}
            </button>
          </div>
        )}
      </div>

      <div>
        <h2>{data.isOwner ? 'Teslimler' : 'Teslimim'}</h2>
        {data.isOwner ? (
          <SubmissionTracker assignmentId={data.id} />
        ) : (
          <StudentSubmission assignment={data} />
        )}
      </div>

      <Comments assignmentId={data.id} isTeacher={data.isOwner} />
    </section>
  )
}
