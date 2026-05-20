import type { UserDetail } from '../../types'
import { formatDateBr, formatHoursMinutes, formatInt } from '../../format'
import './UserList.css'

type Props = {
  users: UserDetail[]
}

export function UserList({ users }: Props) {
  if (users.length === 0) {
    return <div className="empty">Nenhum usuário encontrado para os filtros selecionados.</div>
  }

  return (
    <div className="user-list" aria-label="Detalhamento por usuário">
      {users.map((u) => (
        <article key={u.id} className="user-card">
          <header className="user-card-head">
            <div>
              <div className="user-name">{u.name}</div>
              <div className="user-last-login">
                Último login: {formatDateBr(u.lastLogin)}
              </div>
            </div>
            <span className={`badge ${u.isActive ? 'badge-active' : 'badge-inactive'}`}>
              {u.isActive ? 'Ativo' : 'Inativo'}
            </span>
          </header>
          <div className="user-metrics">
            <div className="user-metric">
              <span className="user-metric-label">Tempo total</span>
              <span className="user-metric-value">{formatHoursMinutes(u.totalActiveSeconds)}</span>
            </div>
            <div className="user-metric">
              <span className="user-metric-label">Média/dia</span>
              <span className="user-metric-value">{formatHoursMinutes(u.averageDailySeconds)}</span>
            </div>
            <div className="user-metric">
              <span className="user-metric-label">Tempo máquina</span>
              <span className="user-metric-value">{formatHoursMinutes(u.machineProcessingSeconds)}</span>
            </div>
            <div className="user-metric">
              <span className="user-metric-label">Sessões</span>
              <span className="user-metric-value">{formatInt(u.sessions)}</span>
            </div>
          </div>
        </article>
      ))}
    </div>
  )
}
