import { useMemo } from 'react'
import {
  CartesianGrid,
  Legend,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import type { DailyUsagePoint, UserDetail } from '../../types'
import { formatHoursMinutes, shortDay } from '../../format'
import './DailyUsageChart.css'

const PALETTE = ['#f97316', '#3b82f6', '#10b981', '#8b5cf6', '#ef4444', '#eab308', '#06b6d4', '#a855f7']

type Props = {
  dailyUsage: DailyUsagePoint[]
  users: UserDetail[]
}

export function DailyUsageChart({ dailyUsage, users }: Props) {
  const { data, series } = useMemo(() => {
    const ordered = [...users].sort((a, b) => b.totalActiveSeconds - a.totalActiveSeconds)
    const top = ordered.slice(0, 6)
    const data = dailyUsage.map((point) => {
      const row: Record<string, number | string> = { date: point.date, label: shortDay(point.date) }
      for (const u of top) {
        row[u.name] = Math.round((point.secondsByUser[u.name] ?? 0) / 60)
      }
      return row
    })
    return { data, series: top.map((u, i) => ({ name: u.name, color: PALETTE[i % PALETTE.length] })) }
  }, [dailyUsage, users])

  if (data.length === 0) {
    return <div className="empty">Sem dados de uso diário no período selecionado.</div>
  }

  return (
    <ResponsiveContainer width="100%" height={300}>
      <LineChart data={data} margin={{ top: 10, right: 16, bottom: 0, left: -10 }}>
        <CartesianGrid stroke="#eef0f5" strokeDasharray="3 3" vertical={false} />
        <XAxis dataKey="label" tick={{ fontSize: 11, fill: '#94a3b8' }} tickLine={false} axisLine={{ stroke: '#e5e7eb' }} />
        <YAxis
          tick={{ fontSize: 11, fill: '#94a3b8' }}
          tickLine={false}
          axisLine={{ stroke: '#e5e7eb' }}
          tickFormatter={(v: number) => `${v}m`}
        />
        <Tooltip
          content={({ active, payload, label }) =>
            active && payload && payload.length > 0 ? (
              <div className="chart-tooltip">
                <div className="chart-tooltip-label">{label}</div>
                {payload.map((p) => (
                  <div className="chart-tooltip-row" key={String(p.dataKey)}>
                    <span>
                      <span className="tt-swatch" style={{ background: String(p.color) }} />
                      {p.name}
                    </span>
                    <span>{formatHoursMinutes(Number(p.value) * 60)}</span>
                  </div>
                ))}
              </div>
            ) : null
          }
        />
        <Legend wrapperStyle={{ fontSize: 11 }} iconType="circle" />
        {series.map((s) => (
          <Line
            key={s.name}
            type="monotone"
            dataKey={s.name}
            stroke={s.color}
            strokeWidth={2}
            dot={{ r: 3 }}
            activeDot={{ r: 5 }}
          />
        ))}
      </LineChart>
    </ResponsiveContainer>
  )
}
