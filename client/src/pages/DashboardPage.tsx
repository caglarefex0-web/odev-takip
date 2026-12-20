import { useAuth } from '../auth'

export default function DashboardPage() {
  const { user } = useAuth()
  if (!user) return null

  const firstName = user.fullName.split(' ')[0]

  if (user.role === 'Teacher') {
    return (
      <section>
        <h1>Merhaba {firstName} 👋</h1>
        <p className="muted">Öğretmen paneli</p>
        <div className="card empty">
          <p>Henüz bir sınıfınız yok.</p>
          <p className="muted small">Sınıf açma özelliği bir sonraki adımda eklenecek.</p>
        </div>
      </section>
    )
  }

  return (
    <section>
      <h1>Merhaba {firstName} 👋</h1>
      <p className="muted">Öğrenci paneli</p>
      <div className="card empty">
        <p>Henüz bir sınıfa katılmadınız.</p>
        <p className="muted small">Öğretmeninizin verdiği kodla katılma özelliği bir sonraki adımda eklenecek.</p>
      </div>
    </section>
  )
}
