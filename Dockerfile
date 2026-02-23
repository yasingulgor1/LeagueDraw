# syntax=docker/dockerfile:1
# Adesso League Draw API - multi-stage build, best practices

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# Copy solution and project files first (better layer caching)
COPY Adesso.LeagueDraw.sln ./
COPY src/Adesso.LeagueDraw.Api/Adesso.LeagueDraw.Api.csproj src/Adesso.LeagueDraw.Api/
COPY src/Adesso.LeagueDraw.Application/Adesso.LeagueDraw.Application.csproj src/Adesso.LeagueDraw.Application/
COPY src/Adesso.LeagueDraw.Domain/Adesso.LeagueDraw.Domain.csproj src/Adesso.LeagueDraw.Domain/
COPY src/Adesso.LeagueDraw.Infrastructure/Adesso.LeagueDraw.Infrastructure.csproj src/Adesso.LeagueDraw.Infrastructure/

RUN dotnet restore src/Adesso.LeagueDraw.Api/Adesso.LeagueDraw.Api.csproj

COPY src/ ./src/
RUN dotnet publish src/Adesso.LeagueDraw.Api/Adesso.LeagueDraw.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app

# curl for healthchecks (e.g. in docker-compose / K8s)
RUN apk add --no-cache curl

# Create non-root user (security best practice)
RUN addgroup -g 1000 appgroup && adduser -u 1000 -G appgroup -D appuser

# Data directory for SQLite (persistent volume in K8s/Docker)
RUN mkdir -p /app/data && chown -R appuser:appgroup /app

USER appuser

# ASP.NET Core listens on 8080 by default in container
ENV ASPNETCORE_URLS=http://+:8080
# SQLite DB path (mount volume at /app/data for persistence)
ENV ConnectionStrings__DefaultConnection=Data Source=/app/data/leaguedraw.db
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Adesso.LeagueDraw.Api.dll"]
