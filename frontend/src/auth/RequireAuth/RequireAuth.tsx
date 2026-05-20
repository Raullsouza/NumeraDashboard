import type { ReactNode } from 'react'
import { useAuth } from '../AuthContext'
import { Login } from '../Login/Login'

export function RequireAuth({ children }: { children: ReactNode }) {
  const { token } = useAuth()
  if (!token) return <Login />
  return <>{children}</>
}
