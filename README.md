# Numera Dashboard — Tempo de Uso por Usuário

Dashboard para controle de uso da plataforma AI Númera por **cliente**, **empresa** e **usuário**.

> Backend roda hoje com **dados mockados em memória** (`MockDataStore`). O contrato `IDataStore` foi desenhado para ser trocado por uma implementação **SQL Server + EF Core** sem alterar Controllers, DTOs ou regras de negócio. Veja [Integração com SQL Server](#integração-com-sql-server).

---

## Stack

| Camada    | Tecnologia                                              |
|-----------|---------------------------------------------------------|
| Frontend  | React 19 + TypeScript + Vite + Recharts                 |
| Backend   | ASP.NET Core 10 Web API (controllers)                   |
| Testes    | xUnit + `Microsoft.Extensions.TimeProvider.Testing`     |
| Mock      | `MockDataStore` (seed determinístico em memória)        |
| Próximo   | EF Core 10 + `Microsoft.EntityFrameworkCore.SqlServer`  |

## Estrutura do repositório

```
numera-dashboard/
├── backend/
│   ├── Numera.Dashboard.slnx
│   ├── Numera.Dashboard.Api/
│   │   ├── Controllers/DashboardController.cs
│   │   ├── Interfaces/
│   │   │   ├── IDashboardService.cs
│   │   │   └── IDataStore.cs              ← ponto de extensão para banco real
│   │   ├── Models/
│   │   │   ├── Entities.cs                ← Client / Company / User / Session
│   │   │   ├── Dtos.cs
│   │   │   └── DashboardQuery.cs
│   │   ├── Mock/MockDataStore.cs          ← implementação em memória (default)
│   │   ├── Services/
│   │   │   ├── DashboardService.cs
│   │   │   └── SavingsCalculator.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json   ← Cors:AllowedOrigins
│   │   └── Program.cs
│   └── Numera.Dashboard.Api.Tests/
│       ├── SavingsCalculatorTests.cs
│       └── DashboardServiceTests.cs       ← usa FakeTimeProvider
└── frontend/
    ├── src/
    │   ├── hooks/useDashboard.ts
    │   ├── components/
    │   │   ├── ErrorBoundary.tsx
    │   │   ├── FiltersBar.tsx
    │   │   ├── KpiCards.tsx
    │   │   ├── UserList.tsx
    │   │   ├── DailyUsageChart.tsx
    │   │   └── MachineVsHumanChart.tsx
    │   ├── api.ts
    │   ├── format.ts
    │   ├── types.ts
    │   ├── App.tsx
    │   └── main.tsx
    ├── vite.config.ts                     ← proxy /api → http://localhost:5080
    └── package.json
```

---

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/) e npm 10+
- (Opcional para o plano SQL Server) **SQL Server 2019+** local, LocalDB ou container Docker.

---

## Como executar localmente

Abra **dois terminais** — um para o backend, outro para o frontend.

### 1) Backend — porta 5080

```powershell
cd backend
dotnet run --project Numera.Dashboard.Api --urls http://localhost:5080
```

Smoke test:

```powershell
curl http://localhost:5080/api/dashboard/clients
```

OpenAPI: <http://localhost:5080/openapi/v1.json>

### 2) Frontend — porta 5273

```powershell
cd frontend
npm install
npm run dev
```

Acesse <http://localhost:5273>. O Vite faz proxy de `/api/*` para `http://localhost:5080`, então não há necessidade de configurar CORS no navegador. Em outros hosts, ajuste `Cors:AllowedOrigins` em `appsettings.Development.json`.

### Rodar os testes

```powershell
cd backend
dotnet test
```

Cobertura atual: `SavingsCalculator` (regras de economia/granularidade) e `DashboardService` (cutoff de inatividade com `FakeTimeProvider`, recorte por período).

---

## API

Base: `http://localhost:5080/api/dashboard`

| Método | Rota                                       | Descrição                                                                      |
|--------|--------------------------------------------|--------------------------------------------------------------------------------|
| GET    | `/clients`                                 | Lista clientes                                                                 |
| GET    | `/companies?clientId=`                     | Lista empresas (opcionalmente filtradas por cliente)                           |
| GET    | `/users?clientId=&companyId=`              | Lista usuários (opcionalmente filtrados por empresa ou cliente)                |
| GET    | `/?clientId=&companyId=&userId=&from=&to=` | Payload completo do dashboard (KPIs, usuários, séries diárias e comparativos)  |

Período padrão: últimos 30 dias terminando hoje (UTC) quando `from`/`to` não são informados. Datas no formato `yyyy-MM-dd`.

Erros de validação devolvem `application/problem+json` (`ValidationProblemDetails`).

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
  "machineVsHuman": {
    "entriesProcessed": 2430000,
    "humanEquivalentHours": 24.3,
    "savingsTotal": 81648.0,
    "usersByTime": []
  },
  "period": { "from": "2026-04-19", "to": "2026-05-18", "savingsGranularity": "month" }
}
```

---

## Regras de negócio

### Cálculo de economia (`SavingsCalculator`)

- Salário base: **R$ 3.000,00 / mês**
- Capacidade manual: **100.000 lançamentos a cada 8 horas**
- Jornada: **22 dias úteis / mês**, **8h / dia** ⇒ hora-homem = R$ 3.000 / 176 ≈ **R$ 17,05**

```
HumanHours = entriesProcessed / 100_000 * 8
Total      = HumanHours * (3000 / 176)
PerDay     = Total / (dias do período)
PerMonth   = PerDay * 22
PerYear    = PerMonth * 12
```

A granularidade (`day | month | year`) é escolhida pelo backend a partir do tamanho do período e exibida no card **Total Economizado**.

### Status ativo/inativo

Usuário é **inativo** se o último login está há mais de **7 dias** em relação ao `TimeProvider` injetado (em produção, `TimeProvider.System`; nos testes, `FakeTimeProvider`).

### Período padrão

Últimos 30 dias terminando hoje (UTC).

---

## Recursos da tela

- **Filtros**: Cliente → Empresa → Usuário (encadeados) + período (`from`/`to`)
- **6 cards de KPI** com acento colorido: Tempo Total Ativo · Média por Usuário · Sessões por Usuário · Usuários Ativos · Tempo Máquina · Total Economizado
- **Detalhamento por usuário**: nome, último login, tempo total, média/dia, tempo máquina, sessões, badge ativo/inativo
- **Gráfico de linhas**: distribuição diária de uso (top 6 usuários por tempo total)
- **Comparativo Máquina × Humano**: lançamentos processados, equivalência humana (h), economia total e barras horizontais por usuário
- **ErrorBoundary** em volta da árvore previne tela em branco em caso de erro fatal de render

---

## Integração com SQL Server

O backend já vem **scaffolded** para SQL Server via EF Core 10. A escolha entre **mock em memória** e **banco real** é controlada por um único flag em `appsettings.Development.json`:

```json
"UseSqlServer": false,
"ConnectionStrings": {
  "Numera": "Server=(localdb)\\MSSQLLocalDB;Database=NumeraDashboard;Trusted_Connection=True;Encrypt=False"
}
```

Default é `false` (mock) para que o projeto rode sem dependência externa.

### Como está organizado

| Arquivo                                | Papel                                                            |
|----------------------------------------|------------------------------------------------------------------|
| `Interfaces/IDataStore.cs`             | Fronteira de dados — abstrai mock vs. banco real                 |
| `Mock/MockDataStore.cs`                | Implementação em memória (default)                               |
| `Data/NumeraDbContext.cs`              | `DbContext` mapeando Client/Company/User/Session com índices     |
| `Data/SqlDataStore.cs`                 | Implementação de `IDataStore` sobre `NumeraDbContext`            |
| `Program.cs`                           | Lê `UseSqlServer` e registra a implementação correspondente      |

`Program.cs`:

```csharp
if (builder.Configuration.GetValue<bool>("UseSqlServer"))
{
    var cs = builder.Configuration.GetConnectionString("Numera")
        ?? throw new InvalidOperationException("UseSqlServer=true exige ConnectionStrings:Numera.");
    builder.Services.AddDbContext<NumeraDbContext>(opt => opt.UseSqlServer(cs));
    builder.Services.AddScoped<IDataStore, SqlDataStore>();
}
else
{
    builder.Services.AddSingleton<IDataStore, MockDataStore>();
}
```

### Ativar o SQL Server (passo a passo)

#### 1) Subir uma instância

Escolha **uma** das opções:

- **LocalDB** (já vem com Visual Studio / SQL Server Express). Connection string default funciona.
- **SQL Server local**: `Server=localhost;Database=NumeraDashboard;User Id=sa;Password=...;TrustServerCertificate=True`
- **Docker**: `docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Your_strong_password" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest` → `Server=localhost,1433;Database=NumeraDashboard;User Id=sa;Password=Your_strong_password;TrustServerCertificate=True`
- **Azure SQL**: use a string do portal e prefira autenticação Entra ID em produção.

Ajuste `ConnectionStrings:Numera` em `appsettings.Development.json` se não for usar LocalDB.

#### 2) Criar o banco e as tabelas

```powershell
dotnet tool install --global dotnet-ef       # uma vez por máquina
cd backend\Numera.Dashboard.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### 3) Ligar o flag

`appsettings.Development.json`:

```json
"UseSqlServer": true
```

Ou via variável de ambiente em PowerShell:

```powershell
$env:UseSqlServer = "true"
dotnet run --project Numera.Dashboard.Api --urls http://localhost:5080
```

#### 4) Validar

```powershell
curl http://localhost:5080/api/dashboard/clients
```

Como o banco está vazio na primeira execução, a lista vem `[]`. Popule com seu próprio seed/import e os Controllers, DTOs, `DashboardService` e o frontend continuam idênticos.

### Notas e próximos passos

- **`SqlDataStore` é `Scoped`** porque o `DbContext` é `Scoped` — registrar como `Singleton` lançaria erro de captive dependency.
- **Performance**: a implementação atual chama `.ToList()` em cada propriedade para preservar o contrato `IReadOnlyList<T>` do `MockDataStore`. Para volumes grandes, evolua `IDataStore` para expor `IQueryable<T>` e mova os filtros de `DashboardService` para o store — o SQL Server faz o trabalho de filtro/agregação no servidor.
- **Records como entidades**: os tipos em `Models/Entities.cs` são `record` posicionais e mapeiam direto via construtor. Se você adicionar navigation properties mais tarde, é provável que valha trocar por `class` com `init`-setters.
- **Seed**: copie a lógica do `MockDataStore` para um `DbInitializer` (idempotente) e chame após `database update` se quiser dados de exemplo no banco.

---

## Decisões de design

- **`IDataStore` como fronteira de dados** — Mock e SQL Server são intercambiáveis; `DashboardService` não conhece o storage.
- **`TimeProvider` injetado** — `DateTime.UtcNow` não aparece nos services; testes usam `FakeTimeProvider`.
- **DTOs isolados das entidades** para evitar acoplamento entre camadas (`Models/Dtos.cs`).
- **CamelCase JSON** + `JsonStringEnumConverter` (camelCase) para consumo direto no frontend.
- **`AddProblemDetails` + `UseExceptionHandler`** centralizam respostas de erro em `application/problem+json`.
- **CORS configurável** via `Cors:AllowedOrigins` (com fallback no `Program.cs`).
- **Frontend sem state-manager externo** — `useState`/`useEffect` extraídos para o hook `useDashboard` mantêm a `App.tsx` declarativa. Migrar para TanStack Query é um upgrade direto quando crescer.
- **ErrorBoundary** em `main.tsx` evita tela branca em falha de render.
- **Recharts** + `ResponsiveContainer` para gráficos auto-ajustáveis.
- **CSS puro com variáveis** (sem Tailwind/styled-components) — build leve e legível.
