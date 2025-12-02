# PropostaService API Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SeguroPlataforma.sln ./
COPY src/PropostaService/PropostaService.Api/PropostaService.Api.csproj src/PropostaService/PropostaService.Api/
COPY src/PropostaService/PropostaService.Application/PropostaService.Application.csproj src/PropostaService/PropostaService.Application/
COPY src/PropostaService/PropostaService.Domain/PropostaService.Domain.csproj src/PropostaService/PropostaService.Domain/
COPY src/PropostaService/PropostaService.Infrastructure/PropostaService.Infrastructure.csproj src/PropostaService/PropostaService.Infrastructure/

RUN dotnet restore src/PropostaService/PropostaService.Api/PropostaService.Api.csproj

COPY . .
RUN dotnet publish src/PropostaService/PropostaService.Api/PropostaService.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PropostaService.Api.dll"]
