# Numera Dashboard — Tempo de Uso por Usuário

Dashboard para controle de uso da plataforma AI Númera por **cliente**, **empresa** e **usuário** — desenvolvido conforme o teste prático.

> Status: estrutura completa com **dados mockados** no backend. Pronto para troca por um banco real (basta substituir `IDataStore`).

## Stack

| Camada    | Tecnologia                                  |
|-----------|---------------------------------------------|
| Frontend  | React 19 + TypeScript + Vite + Recharts     |
| Backend   | ASP.NET Core 10 Web API (controllers)       |
| Mock      | `MockDataStore` (seed determinístico)       |
| Próximo   | EF Core + provider real (a definir)         |

## Estrutura do repositório

```
numera-dashboard/
├── backend/
│   ├── Numera.Dashboard.slnx
│   └── Numera.Dashboard.Api/
│       ├── Controllers/DashboardController.cs
│       ├── Models/ (Entities + DTOs)
│       ├── Mock/MockDataStore.cs
│       ├── Services/DashboardService.cs
│       ├── Services/SavingsCalculator.cs
│       └── Program.cs
└── frontend/
    ├── src/
    │   ├── components/ (FiltersBar, KpiCards, UserList, charts)
    │   ├── api.ts
    │   ├── format.ts
    │   ├── types.ts
    │   ├── App.tsx
    │   └── main.tsx
    ├── vite.config.ts  (proxy /api → http://localhost:5080)
    └── package.json
```

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) (também roda em SDK 8/9 alterando `TargetFramework`)
- [Node.js 20+](https://nodejs.org/) e npm 10+

## Como executar localmente

Abra **dois terminais**.

### 1) Backend — porta 5080

```bash
cd numera-dashboard/backend
dotnet run --project Numera.Dashboard.Api --urls http://localhost:5080
```

Smoke test:

```bash
curl http://localhost:5080/api/dashboard/clients
```

OpenAPI: <http://localhost:5080/openapi/v1.json>

### 2) Frontend — porta 5273

```bash
cd numera-dashboard/frontend
npm install
npm run dev
```

Acesse: <http://localhost:5273>

O Vite faz proxy de `/api/*` para `http://localhost:5080`, então não há necessidade de configurar CORS no navegador.

## API

Base: `http://localhost:5080/api/dashboard`

| Método | Rota                         | Descrição                                          |
|--------|------------------------------|----------------------------------------------------|
| GET    | `/clients`                   | Lista clientes                                     |
| GET    | `/companies?clientId=`       | Lista empresas (opcionalmente filtradas por cliente) |
| GET    | `/users?companyId=`          | Lista usuários (opcionalmente filtrados por empresa) |
| GET    | `/?clientId=&companyId=&userId=&from=&to=` | Payload completo do dashboard (KPIs, usuários, séries diárias e comparativos) |

Padrão de período: últimos 30 dias terminando hoje (UTC) quando `from`/`to` não são informados. Datas no formato `yyyy-MM-dd`.

### Exemplo de resposta `GET /api/dashboard`

```json
{
  "kpis": {
    "totalActiveSeconds": 237300,
    "averageActiveSecondsPerUser": 59325,
    "totalSessions": 16,
    "activeUsers": 3,
    "inactiveUsers": 1,
    "machineProcessingSeconds": 102285,
    "savings": { "day": 1647.6, "month": 36247.2, "year": 81648.0, "total": 81648.0 }
  },
  "users": [ /* UserDetailDto[] */ ],
  "dailyUsage": [ /* DailyUsagePointDto[] */ ],
  "machineVsHuman": { "entriesProcessed": 2430000, "humanEquivalentHours": 24.3, "savingsTotal": 81648.0, "usersByTime": [] },
  "period": { "from": "2026-04-19", "to": "2026-05-18", "savingsGranularity": "month" }
}
```

## Regras de negócio implementadas

### Cálculo de economia (`SavingsCalculator`)

- Salário base: **R$ 3.000,00 / mês**
- Capacidade manual: **100.000 lançamentos a cada 8 horas**
- Jornada considerada: **22 dias úteis / mês**, **8h / dia** ⇒ hora-homem = R$ 3.000 / 176 ≈ **R$ 17,05**

```
HumanHours = entriesProcessed / 100_000 * 8
Total      = HumanHours * (3000 / 176)
PerDay     = Total / (dias do período)
PerMonth   = PerDay * 22
PerYear    = PerMonth * 12
```

A granularidade (`day | month | year`) é escolhida automaticamente pelo backend a partir do tamanho do período e exibida na KPI **Total Economizado**.

### Status ativo/inativo

Um usuário é **inativo** se o último login está há mais de **7 dias**.

### Período padrão

Últimos 30 dias terminando hoje (UTC).

## Recursos da tela

- **Filtros**: Cliente → Empresa → Usuário (encadeados) + período (`from`/`to`)
- **6 cards de KPI** com acento colorido conforme a referência:
  - Tempo Total Ativo · Média por Usuário · Sessões por Usuário · Usuários Ativos · Tempo Máquina · Total Economizado
- **Detalhamento por usuário**: cards com nome, último login, tempo total, média/dia, tempo máquina, sessões e badge ativo/inativo
- **Gráfico de linhas**: distribuição diária de uso (top 6 usuários por tempo total)
- **Comparativo Máquina × Humano**:
  - Métricas: lançamentos processados, equivalência humana (h), economia total
  - Barras horizontais por usuário (minutos ativos)

## Substituição dos dados mockados por banco real

Toda a fronteira de dados está em `Numera.Dashboard.Api/Mock/MockDataStore.cs`, que implementa:

```csharp
public interface IDataStore
{
    IReadOnlyList<Client>  Clients   { get; }
    IReadOnlyList<Company> Companies { get; }
    IReadOnlyList<User>    Users     { get; }
    IReadOnlyList<Session> Sessions  { get; }
}
```

Para integrar com um banco real, crie outra implementação (por exemplo, `EfDataStore` com `DbContext`) e troque o `AddSingleton<IDataStore, MockDataStore>()` em `Program.cs`. Os tipos `Entities.cs` já modelam o domínio mínimo (Client/Company/User/Session) e podem virar entidades EF Core sem alteração nos DTOs ou no `DashboardService`.

## Decisões de design

- **DTOs** isolados das entidades para evitar acoplamento entre camadas (`Models/Dtos.cs`).
- **CamelCase JSON** + `JsonStringEnumConverter` (camelCase) — facilita consumo no frontend.
- **CORS dev-friendly**: política `_devFrontend` aceita `localhost:5173`.
- **Frontend sem state-manager externo**: `useState` + `useEffect` bastam para a tela atual.
- **Recharts** + `ResponsiveContainer` para gráficos auto-ajustáveis.
- **CSS puro com variáveis** (sem Tailwind/styled-components) — mantém build leve e legível.
- **Sem dependências em backends externos**: o frontend faz fetch via `fetch` nativo + proxy do Vite.
