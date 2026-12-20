import { Link, Outlet, useNavigate } from 'react-router-dom'
import { roleLabel, useAuth } from '../auth'

export default function Layout() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  async function handleLogout() {
    await logout()
    navigate('/giris', { replace: true })
  }

  return (
    <>
      <header className="topbar">
        <div className="topbar-inner">
          <Link to="/" className="brand">
            📚 Ödev Takip
          </Link>
          {user && (
            <div className="topbar-user">
              <span className="user-name">
                {user.fullName} <span className="badge">{roleLabel[user.role]}</span>
              </span>
              <button className="btn btn-ghost" onClick={handleLogout}>
                Çıkış
              </button>
            </div>
          )}
        </div>
      </header>
      <main className="container">
        <Outlet />
      </main>
    </>
  )
}
