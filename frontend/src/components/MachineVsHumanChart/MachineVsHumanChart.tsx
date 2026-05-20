import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import type { MachineVsHuman } from '../../types'
import { formatBRL, formatHoursMinutes, formatInt } from '../../format'
import './MachineVsHumanChart.css'

type Props = { data: MachineVsHuman }

export function MachineVsHumanChart({ data }: Props) {
  const chartData = data.usersByTime
    .filter((u) => u.totalActiveSeconds > 0)
    .map((u) => ({
      name: u.name,
      minutes: Math.round(u.totalActiveSeconds / 60),
    }))

  return (
    <div>
      <div className="machine-grid">
        <div className="machine-metric">
          <div className="machine-metric-label">Lançamentos processados</div>
          <div className="machine-metric-value blue">{formatInt(data.entriesProcessed)}</div>
        </div>
        <div className="machine-metric">
          <div className="machine-metric-label">Equivalência humana</div>
          <div className="machine-metric-value blue">{data.humanEquivalentHours.toFixed(1)} h</div>
        </div>
        <div className="machine-metric">
          <div className="machine-metric-label">Economia total estimada</div>
          <div className="machine-metric-value green">{formatBRL(data.savingsTotal)}</div>
        </div>
      </div>

      {chartData.length === 0 ? (
        <div className="empty">Sem dados para o comparativo entre usuários.</div>
      ) : (
        <ResponsiveContainer width="100%" height={Math.max(180, chartData.length * 36)}>
          <BarChart
            data={chartData}
            layout="vertical"
            margin={{ top: 8, right: 32, bottom: 8, left: 16 }}
          >
            <CartesianGrid stroke="#eef0f5" strokeDasharray="3 3" horizontal={false} />
            <XAxis
              type="number"
              tick={{ fontSize: 11, fill: '#94a3b8' }}
              tickFormatter={(v: number) => `${v}m`}
              axisLine={{ stroke: '#e5e7eb' }}
              tickLine={false}
            />
            <YAxis
              type="category"
              dataKey="name"
              tick={{ fontSize: 12, fill: '#475569' }}
              width={120}
              axisLine={{ stroke: '#e5e7eb' }}
              tickLine={false}
            />
            <Tooltip
              cursor={{ fill: 'rgba(59, 130, 246, 0.08)' }}
              content={({ active, payload, label }) =>
                active && payload && payload.length > 0 ? (
                  <div className="chart-tooltip">
                    <div className="chart-tooltip-label">{label}</div>
                    <div className="chart-tooltip-row">
                      <span>Tempo ativo</span>
                      <span>{formatHoursMinutes(Number(payload[0].value) * 60)}</span>
                    </div>
                  </div>
                ) : null
              }
            />
            <Bar dataKey="minutes" fill="#3b82f6" radius={[0, 6, 6, 0]} />
          </BarChart>
        </ResponsiveContainer>
      )}
    </div>
  )
}
