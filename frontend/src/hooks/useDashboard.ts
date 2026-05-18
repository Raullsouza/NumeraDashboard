import { useEffect, useState } from 'react'
import { api } from '../api'
import type { DashboardResponse, Filters } from '../types'

export type UseDashboardResult = {
  data: DashboardResponse | null
  loading: boolean
  error: string | null
}

export function useDashboard(filters: Filters): UseDashboardResult {
  const [data, setData] = useState<DashboardResponse | null>(null)
  const [loading, setLoading] = useState<boolean>(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false
    setLoading(true)
    setError(null)
    api
      .dashboard(filters)
      .then((res) => {
        if (cancelled) return
        setData(res)
      })
      .catch((err: unknown) => {
        if (cancelled) return
        setError(err instanceof Error ? err.message : 'Erro desconhecido')
      })
      .finally(() => {
        if (cancelled) return
        setLoading(false)
      })
    return () => {
      cancelled = true
    }
  }, [filters])

  return { data, loading, error }
}
