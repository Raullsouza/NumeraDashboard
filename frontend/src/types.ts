export type Client = { id: string; name: string }
export type Company = { id: string; clientId: string; name: string }
export type User = { id: string; companyId: string; name: string; email: string }

export type Savings = {
  day: number
  month: number
  year: number
  total: number
}

export type Kpis = {
  totalActiveSeconds: number
  averageActiveSecondsPerUser: number
  totalSessions: number
  activeUsers: number
  inactiveUsers: number
  machineProcessingSeconds: number
  savings: Savings
}

export type UserDetail = {
  id: string
  name: string
  lastLogin: string | null
  totalActiveSeconds: number
  averageDailySeconds: number
  machineProcessingSeconds: number
  sessions: number
  isActive: boolean
}

export type DailyUsagePoint = {
  date: string
  secondsByUser: Record<string, number>
}

export type UserBar = {
  name: string
  totalActiveSeconds: number
}

export type MachineVsHuman = {
  entriesProcessed: number
  humanEquivalentHours: number
  savingsTotal: number
  usersByTime: UserBar[]
}

export type SavingsGranularity = 'day' | 'month' | 'year'

export type DashboardResponse = {
  kpis: Kpis
  users: UserDetail[]
  dailyUsage: DailyUsagePoint[]
  machineVsHuman: MachineVsHuman
  period: {
    from: string
    to: string
    savingsGranularity: SavingsGranularity
  }
}

export type Filters = {
  clientId?: string
  companyId?: string
  userId?: string
  from: string
  to: string
}
