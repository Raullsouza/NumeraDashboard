import { useEffect, useState } from 'react'
import { api } from '../../api'
import type { Client, Company, Filters, User } from '../../types'
import './FiltersBar.css'

type Props = {
  value: Filters
  onChange: (next: Filters) => void
}

export function FiltersBar({ value, onChange }: Props) {
  const [clients, setClients] = useState<Client[]>([])
  const [companies, setCompanies] = useState<Company[]>([])
  const [users, setUsers] = useState<User[]>([])

  useEffect(() => {
    api.clients().then(setClients).catch(() => setClients([]))
  }, [])

  useEffect(() => {
    api.companies(value.clientId).then(setCompanies).catch(() => setCompanies([]))
  }, [value.clientId])

  useEffect(() => {
    api
      .users({ clientId: value.clientId, companyId: value.companyId })
      .then(setUsers)
      .catch(() => setUsers([]))
  }, [value.clientId, value.companyId])

  function update<K extends keyof Filters>(key: K, val: Filters[K]) {
    const next = { ...value, [key]: val }
    if (key === 'clientId') {
      next.companyId = undefined
      next.userId = undefined
    }
    if (key === 'companyId') {
      next.userId = undefined
    }
    onChange(next)
  }

  return (
    <div className="filters">
      <div className="filter-field">
        <label className="filter-label" htmlFor="client">Cliente</label>
        <select
          id="client"
          className="filter-control"
          value={value.clientId ?? ''}
          onChange={(e) => update('clientId', e.target.value || undefined)}
        >
          <option value="">Todos</option>
          {clients.map((c) => (
            <option key={c.id} value={c.id}>{c.name}</option>
          ))}
        </select>
      </div>

      <div className="filter-field">
        <label className="filter-label" htmlFor="company">Empresa</label>
        <select
          id="company"
          className="filter-control"
          value={value.companyId ?? ''}
          onChange={(e) => update('companyId', e.target.value || undefined)}
        >
          <option value="">Todas</option>
          {companies.map((c) => (
            <option key={c.id} value={c.id}>{c.name}</option>
          ))}
        </select>
      </div>

      <div className="filter-field">
        <label className="filter-label">Período</label>
        <div className="period-control">
          <input
            type="date"
            className="filter-control"
            value={value.from}
            max={value.to}
            onChange={(e) => update('from', e.target.value)}
          />
          <input
            type="date"
            className="filter-control"
            value={value.to}
            min={value.from}
            onChange={(e) => update('to', e.target.value)}
          />
        </div>
      </div>

      <div className="filter-field">
        <label className="filter-label" htmlFor="user">Usuário</label>
        <select
          id="user"
          className="filter-control"
          value={value.userId ?? ''}
          onChange={(e) => update('userId', e.target.value || undefined)}
        >
          <option value="">Todos</option>
          {users.map((u) => (
            <option key={u.id} value={u.id}>{u.name}</option>
          ))}
        </select>
      </div>

      <button
        type="button"
        className="filter-reset"
        onClick={() => onChange({
          from: value.from,
          to: value.to,
        })}
      >
        Limpar
      </button>
    </div>
  )
}
