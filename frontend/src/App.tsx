import { useEffect, useMemo, useState } from 'react'
import './App.css'
import { api } from './api'
import { isoDaysAgo, isoToday } from './format'
import type { DashboardResponse, Filters, SavingsGranularity } from './types'
import { FiltersBar } from './components/FiltersBar'
import { KpiCards } from './components/KpiCards'
import { UserList } from './components/UserList'
import { DailyUsageChart } from './components/DailyUsageChart'
import { MachineVsHumanChart } from './components/MachineVsHumanChart'

const initialFilters: Filters = {
  from: isoDaysAgo(29),
  to: isoToday(),
}

function App() {
  const [filters, setFilters] = useState<Filters>(initialFilters)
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
        const message = err instanceof Error ? err.message : 'Erro desconhecido'
        setError(message)
      })
      .finally(() => {
        if (cancelled) return
        setLoading(false)
      })
    return () => {
      cancelled = true
    }
  }, [filters])

  const totalUsers = data?.users.length ?? 0
  const granularity: SavingsGranularity = data?.period.savingsGranularity ?? 'month'

  const periodLabel = useMemo(() => {
    if (!data) return ''
    return `${data.period.from} → ${data.period.to}`
  }, [data])

  return (
    <div className="app">
      <div className="app-shell">
        <header className="page-header">
          <div>
            <h1 className="page-title">Dashboard de Tempo de Uso por Usuários</h1>
            <p className="page-subtitle">
              {data
                ? `Período ${periodLabel} · ${data.users.length} usuário(s) no recorte`
                : 'Carregando dados…'}
            </p>
          </div>
          <div className="brand">
            <span className="brand-dot" />
            <span>AI Númera</span>
          </div>
        </header>

        <FiltersBar value={filters} onChange={setFilters} />

        {error && <div className="error-banner">Falha ao carregar dados: {error}</div>}

        {loading && !data && <div className="loading">Carregando dashboard…</div>}

        {data && (
          <>
            <KpiCards
              kpis={data.kpis}
              totalUsers={totalUsers}
              granularity={granularity}
            />

            <div className="split">
              <section className="section">
                <header className="section-header">
                  <h2 className="section-title">Detalhamento por Usuário</h2>
                  <span className="section-sub">{data.users.length} usuários</span>
                </header>
                <UserList users={data.users} />
              </section>

              <div className="charts-grid">
                <section className="section">
                  <header className="section-header">
                    <h2 className="section-title">Distribuição Diária de Uso por Usuários</h2>
                    <span className="section-sub">Top 6 por tempo total · em minutos</span>
                  </header>
                  <DailyUsageChart dailyUsage={data.dailyUsage} users={data.users} />
                </section>

                <section className="section">
                  <header className="section-header">
                    <h2 className="section-title">Capacidade da Máquina × Equivalência Humana</h2>
                    <span className="section-sub">Comparativo de uso entre usuários</span>
                  </header>
                  <MachineVsHumanChart data={data.machineVsHuman} />
                </section>
              </div>
            </div>
          </>
        )}
      </div>
    </div>
  )
}

export default App
