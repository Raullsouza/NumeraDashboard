import { useMemo, useState } from 'react'
import './App.css'
import { isoDaysAgo, isoToday } from './format'
import type { Filters, SavingsGranularity } from './types'
import { FiltersBar } from './components/FiltersBar/FiltersBar'
import { KpiCards } from './components/KpiCards/KpiCards'
import { UserList } from './components/UserList/UserList'
import { DailyUsageChart } from './components/DailyUsageChart/DailyUsageChart'
import { MachineVsHumanChart } from './components/MachineVsHumanChart/MachineVsHumanChart'
import { useDashboard } from './hooks/useDashboard'
import { RequireAuth } from './auth/RequireAuth/RequireAuth'
import { useAuth } from './auth/AuthContext'
import './auth/Logout.css'

const initialFilters: Filters = {
  from: isoDaysAgo(10),
  to: isoToday(),
}

function Dashboard() {
  const [filters, setFilters] = useState<Filters>(initialFilters)
  const { data, loading, error } = useDashboard(filters)
  const { logout } = useAuth()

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
            <button type="button" className="logout-link" onClick={logout}>
              Sair
            </button>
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

function App() {
  return (
    <RequireAuth>
      <Dashboard />
    </RequireAuth>
  )
}

export default App
