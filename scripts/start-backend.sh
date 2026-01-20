#!/bin/bash
# Bash script to start backend services locally
# Usage: ./scripts/start-backend.sh

echo "=== Starting Event Ticketing Platform Backend ==="

# Check if PostgreSQL is running
echo ""
echo "Checking PostgreSQL..."
if ! pg_isready -h localhost -p 5432 > /dev/null 2>&1; then
    echo "WARNING: PostgreSQL doesn't appear to be running!"
    echo "Please start PostgreSQL before continuing."
    echo "You can use Docker: docker run -d -p 5432:5432 -e POSTGRES_PASSWORD=postgres postgres:15-alpine"
    read -p "Continue anyway? (y/n) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        exit 1
    fi
fi

# Check if Redis is running
echo ""
echo "Checking Redis..."
if ! redis-cli -h localhost -p 6379 ping > /dev/null 2>&1; then
    echo "WARNING: Redis doesn't appear to be running!"
    echo "Please start Redis before continuing."
    echo "You can use Docker: docker run -d -p 6379:6379 redis:7-alpine"
    read -p "Continue anyway? (y/n) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        exit 1
    fi
fi

# Set environment variables
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
export ConnectionStrings__Redis="localhost:6379"

echo ""
echo "Starting Host API..."
echo "API will be available at: http://localhost:5134"
echo "Swagger UI will be available at: http://localhost:5134/swagger"
echo ""
echo "Press Ctrl+C to stop"

# Change to Host directory and run
cd src/Host
dotnet run


