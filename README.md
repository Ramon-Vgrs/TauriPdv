# TauriPdv

Aplicacao desktop com Tauri 2, Vue 3, PrimeVue, Pinia, TanStack Vue Query e backend ASP.NET Core em .NET 10.

## Stack

- Tauri 2
- Vue 3 + Vite + TypeScript
- PrimeVue 4 + PrimeIcons
- Pinia para estado local
- TanStack Vue Query para dados remotos/cache
- Tailwind CSS 4 para layout utilitario
- ASP.NET Core Web API em .NET 10
- SQL Server
- DbUp para migrations SQL versionadas

## Banco de dados

A connection string padrao fica em `backend/TauriPdv.Api/appsettings.json`:

```json
"SqlServer": "Server=(localdb)\\MSSQLLocalDB;Database=TauriPdv;Trusted_Connection=True;TrustServerCertificate=True"
```

Para usar outro SQL Server, altere essa connection string ou sobrescreva com variavel de ambiente:

```powershell
$env:ConnectionStrings__SqlServer="Server=localhost;Database=TauriPdv;User Id=sa;Password=SuaSenha;TrustServerCertificate=True"
```

As migrations ficam em:

```text
backend/TauriPdv.Api/Database/Scripts
```

O DbUp roda no startup da API quando `Database:RunMigrationsOnStartup` estiver `true`.

## Desenvolvimento

Instale as dependencias:

```powershell
npm install
dotnet restore TauriPdv.slnx
```

Rodar API e frontend web:

```powershell
npm run dev:all
```

Rodar desktop Tauri:

```powershell
npm run tauri:dev
```

Se quiser rodar separado:

```powershell
npm run dev:api
npm run dev:web
```

## Builds

Frontend:

```powershell
npm run build
```

Backend:

```powershell
dotnet build TauriPdv.slnx
```

Tauri:

```powershell
npm run tauri:build
```
