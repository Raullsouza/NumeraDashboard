import { dispatchUnauthorized, getStoredToken } from './auth/AuthContext'
import type { Client, Company, DashboardResponse, Filters, User } from './types'

const API_BASE = import.meta.env.VITE_API_BASE ?? ''

async function request<T>(path: string): Promise<T> {
  const url = `${API_BASE}${path}`
  const token = getStoredToken()
  const headers: HeadersInit = token ? { Authorization: `Bearer ${token}` } : {}
  const res = await fetch(url, { headers })
  if (res.status === 401) {
    dispatchUnauthorized()
    throw new Error('Sessão expirada — faça login novamente.')
  }
  if (!res.ok) {
    throw new Error(`API ${res.status} ${res.statusText} on ${url}`)
  }
  return (await res.json()) as T
}

export const api = {
  clients: () => request<Client[]>('/api/dashboard/clients'),
  companies: (clientId?: string) => {
    const qs = clientId ? `?clientId=${clientId}` : ''
    return request<Company[]>(`/api/dashboard/companies${qs}`)
  },
  users: (params?: { clientId?: string; companyId?: string }) => {
    const qs = new URLSearchParams()
    if (params?.clientId) qs.set('clientId', params.clientId)
    if (params?.companyId) qs.set('companyId', params.companyId)
    const tail = qs.toString()
    return request<User[]>(`/api/dashboard/users${tail ? `?${tail}` : ''}`)
  },
  dashboard: (filters: Filters) => {
    const params = new URLSearchParams()
    if (filters.clientId) params.set('clientId', filters.clientId)
    if (filters.companyId) params.set('companyId', filters.companyId)
    if (filters.userId) params.set('userId', filters.userId)
    params.set('from', filters.from)
    params.set('to', filters.to)
    return request<DashboardResponse>(`/api/dashboard?${params.toString()}`)
  },
}
