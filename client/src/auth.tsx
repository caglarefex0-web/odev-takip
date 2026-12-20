/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from 'react'
import { api, ApiError, jsonBody } from './api'

export type Role = 'Teacher' | 'Student'

export type User = {
  id: string
  fullName: string
  email: string
  role: Role
}

export const roleLabel: Record<Role, string> = {
  Teacher: 'Öğretmen',
  Student: 'Öğrenci',
}

type AuthContextValue = {
  user: User | null
  loading: boolean
  login: (email: string, password: string) => Promise<User>
  register: (data: { fullName: string; email: string; password: string; role: Role }) => Promise<User>
  logout: () => Promise<void>
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    api<User>('/auth/me')
      .then(setUser)
      .catch((e) => {
        if (!(e instanceof ApiError && e.status === 401)) console.error(e)
        setUser(null)
      })
      .finally(() => setLoading(false))
  }, [])

  const login = useCallback(async (email: string, password: string) => {
    const u = await api<User>('/auth/login', { method: 'POST', body: jsonBody({ email, password }) })
    setUser(u)
    return u
  }, [])

  const register = useCallback(
    async (data: { fullName: string; email: string; password: string; role: Role }) => {
      const u = await api<User>('/auth/register', { method: 'POST', body: jsonBody(data) })
      setUser(u)
      return u
    },
    [],
  )

  const logout = useCallback(async () => {
    await api<void>('/auth/logout', { method: 'POST' }).catch(() => undefined)
    setUser(null)
  }, [])

  return (
    <AuthContext.Provider value={{ user, loading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth, AuthProvider içinde kullanılmalı')
  return ctx
}
