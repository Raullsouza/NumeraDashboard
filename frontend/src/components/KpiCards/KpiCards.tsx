import type { CSSProperties } from 'react'
import type { Kpis, SavingsGranularity } from '../../types'
import { formatBRL, formatHoursMinutes, formatInt } from '../../format'
import './KpiCards.css'

type Props = {
  kpis: Kpis
  totalUsers: number
  granularity: SavingsGranularity
}

const granularityLabel: Record<SavingsGranularity, string> = {
  day: 'Economia por dia',
  month: 'Economia por mês',
  year: 'Economia por ano',
}

export function KpiCards({ kpis, totalUsers, granularity }: Props) {
  const savingsValue =
    granularity === 'day' ? kpis.savings.day
    : granularity === 'month' ? kpis.savings.month
    : kpis.savings.year

  const cards: Array<{
    label: string
    value: string
    hint?: string
    color: string
  }> = [
    {
      label: 'Tempo Total Ativo',
      value: formatHoursMinutes(kpis.totalActiveSeconds),
      hint: 'Soma de uso no período',
      color: 'var(--kpi-orange)',
    },
    {
      label: 'Média por Usuário',
      value: formatHoursMinutes(kpis.averageActiveSecondsPerUser),
      hint: 'Tempo médio ativo / usuário',
      color: 'var(--kpi-yellow)',
    },
    {
      label: 'Sessões por Usuário',
      value: totalUsers === 0 ? '0' : formatInt(kpis.totalSessions / totalUsers),
      hint: `${formatInt(kpis.totalSessions)} sessões no total`,
      color: 'var(--kpi-blue)',
    },
    {
      label: 'Usuários Ativos',
      value: `${kpis.activeUsers}/${kpis.activeUsers + kpis.inactiveUsers}`,
      hint: `${kpis.inactiveUsers} inativos no período`,
      color: 'var(--kpi-purple)',
    },
    {
      label: 'Tempo Máquina Estimado',
      value: formatHoursMinutes(kpis.machineProcessingSeconds),
      hint: 'Processamento auxiliado pela IA',
      color: 'var(--kpi-lilac)',
    },
    {
      label: 'Total Economizado',
      value: formatBRL(savingsValue),
      hint: granularityLabel[granularity],
      color: 'var(--kpi-green)',
    },
  ]

  return (
    <div className="kpi-grid">
      {cards.map((c) => (
        <div
          key={c.label}
          className="kpi-card"
          style={{ '--kpi-color': c.color } as CSSProperties}
        >
          <span className="kpi-label">{c.label}</span>
          <span className="kpi-value">{c.value}</span>
          {c.hint && <span className="kpi-hint">{c.hint}</span>}
        </div>
      ))}
    </div>
  )
}
