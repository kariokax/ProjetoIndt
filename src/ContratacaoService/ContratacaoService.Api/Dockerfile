# ContratacaoService API Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SeguroPlataforma.sln ./
COPY src/ContratacaoService/ContratacaoService.Api/ContratacaoService.Api.csproj src/ContratacaoService/ContratacaoService.Api/
COPY src/ContratacaoService/ContratacaoService.Application/ContratacaoService.Application.csproj src/ContratacaoService/ContratacaoService.Application/
COPY src/ContratacaoService/ContratacaoService.Domain/ContratacaoService.Domain.csproj src/ContratacaoService/ContratacaoService.Domain/
COPY src/ContratacaoService/ContratacaoService.Infrastructure/ContratacaoService.Infrastructure.csproj src/ContratacaoService/ContratacaoService.Infrastructure/

RUN dotnet restore src/ContratacaoService/ContratacaoService.Api/ContratacaoService.Api.csproj

COPY . .
RUN dotnet publish src/ContratacaoService/ContratacaoService.Api/ContratacaoService.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ContratacaoService.Api.dll"]
