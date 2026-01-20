# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/Modules/Events/Events.API/Events.API.csproj", "src/Modules/Events/Events.API/"]
COPY ["src/Modules/Events/Events.Application/Events.Application.csproj", "src/Modules/Events/Events.Application/"]
COPY ["src/Modules/Events/Events.Infrastructure/Events.Infrastructure.csproj", "src/Modules/Events/Events.Infrastructure/"]
COPY ["src/Modules/Events/Events.Domain/Events.Domain.csproj", "src/Modules/Events/Events.Domain/"]
COPY ["src/Shared/SharedKernel/SharedKernel.csproj", "src/Shared/SharedKernel/"]
COPY ["src/Shared/Infrastructure/Infrastructure.csproj", "src/Shared/Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Modules/Events/Events.API/Events.API.csproj"

# Copy all source files
COPY . .

# Build application
WORKDIR "/src/src/Modules/Events/Events.API"
RUN dotnet build "Events.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Events.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Create non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Graceful shutdown
STOPSIGNAL SIGTERM

ENTRYPOINT ["dotnet", "Events.API.dll"]


