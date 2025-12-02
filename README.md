# SeguroPlataforma

## Build
- Solução completa: `dotnet build SeguroPlataforma.sln`
- Só PropostaService: `dotnet build PropostaService.sln`
- Só ContratacaoService: `dotnet build ContratacaoService.sln`

## Executar APIs (local)
1) Suba os bancos (ou tenha Postgres rodando):
   ```bash
   docker compose -f docker/docker-compose.yml up -d proposta-db contratacao-db
   ```
2) Rode PropostaService:
   ```bash
   dotnet run --project src/PropostaService/PropostaService.Api/PropostaService.Api.csproj
   ```
3) Rode ContratacaoService (apontando para o PropostaService):
   ```bash
   set PropostaService__BaseUrl=http://localhost:5222
   dotnet run --project src/ContratacaoService/ContratacaoService.Api/ContratacaoService.Api.csproj
   ```
Swagger abre automaticamente em `/swagger`.

## Migrations (criar tabelas)
PropostaService:
```bash
dotnet ef database update `
  --project src/PropostaService/PropostaService.Infrastructure/PropostaService.Infrastructure.csproj `
  --startup-project src/PropostaService/PropostaService.Api/PropostaService.Api.csproj
```
ContratacaoService:
```bash
dotnet ef database update `
  --project src/ContratacaoService/ContratacaoService.Infrastructure/ContratacaoService.Infrastructure.csproj `
  --startup-project src/ContratacaoService/ContratacaoService.Api/ContratacaoService.Api.csproj
```

## Docker (opcional)
```bash
docker compose -f docker/docker-compose.yml up --build
```

Portas padrão: PropostaService 5001, ContratacaoService 5002, bancos 5433/5434.
