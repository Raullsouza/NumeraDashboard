# AINumera Dashboard

Projeto dividido em duas partes:

- **backend/** — API em ASP.NET Core (.NET 10)
- **frontend/** — App em React + Vite + TypeScript

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)

## Rodando o backend

```bash
cd backend/Numera.Dashboard.Api
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5080`.

Usuário padrão pra login (dev):

- **usuário:** `AINumera`
- **senha:** `AINumera123`


### Rodar os testes

```bash
cd backend/Numera.Dashboard.Api.Tests
dotnet test
```

## Rodando o frontend

```bash
cd frontend
npm install
npm run dev
```

O app sobe em `http://localhost:5273` e já está configurado pra fazer proxy de `/api` pro backend em `localhost:5080`.

Pra rodar tudo junto: abra dois terminais, um pro backend e outro pro frontend.

## Build de produção (frontend)

```bash
cd frontend
npm run build
```

A saída fica em `frontend/dist`.
