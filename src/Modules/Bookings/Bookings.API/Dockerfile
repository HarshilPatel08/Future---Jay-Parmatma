# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/Modules/Bookings/Bookings.API/Bookings.API.csproj", "src/Modules/Bookings/Bookings.API/"]
COPY ["src/Modules/Bookings/Bookings.Application/Bookings.Application.csproj", "src/Modules/Bookings/Bookings.Application/"]
COPY ["src/Modules/Bookings/Bookings.Infrastructure/Bookings.Infrastructure.csproj", "src/Modules/Bookings/Bookings.Infrastructure/"]
COPY ["src/Modules/Bookings/Bookings.Domain/Bookings.Domain.csproj", "src/Modules/Bookings/Bookings.Domain/"]
COPY ["src/Shared/SharedKernel/SharedKernel.csproj", "src/Shared/SharedKernel/"]
COPY ["src/Shared/Infrastructure/Infrastructure.csproj", "src/Shared/Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Modules/Bookings/Bookings.API/Bookings.API.csproj"

# Copy all source files
COPY . .

# Build application
WORKDIR "/src/src/Modules/Bookings/Bookings.API"
RUN dotnet build "Bookings.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Bookings.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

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

ENTRYPOINT ["dotnet", "Bookings.API.dll"]


