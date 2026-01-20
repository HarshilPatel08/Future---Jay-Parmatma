#!/bin/bash
# Bash script to set up local development environment
# Usage: ./scripts/setup-local.sh

echo "=== Setting Up Local Development Environment ==="

# Check if Docker is installed
echo ""
echo "Checking Docker..."
if ! command -v docker &> /dev/null; then
    echo "ERROR: Docker is not installed!"
    echo "Please install Docker: https://www.docker.com/products/docker-desktop"
    exit 1
fi
echo "Docker is installed"

# Check if Docker is running
if ! docker ps &> /dev/null; then
    echo "ERROR: Docker is not running!"
    echo "Please start Docker Desktop"
    exit 1
fi
echo "Docker is running"

# Start PostgreSQL
echo ""
echo "Starting PostgreSQL..."
if docker ps -a --format "{{.Names}}" | grep -q "^event-ticketing-postgres$"; then
    echo "PostgreSQL container exists, starting..."
    docker start event-ticketing-postgres
else
    echo "Creating PostgreSQL container..."
    docker run -d \
        --name event-ticketing-postgres \
        -p 5432:5432 \
        -e POSTGRES_USER=postgres \
        -e POSTGRES_PASSWORD=postgres \
        -e POSTGRES_DB=EventTicketingPlatform \
        postgres:15-alpine
fi

# Wait for PostgreSQL to be ready
echo "Waiting for PostgreSQL to be ready..."
sleep 5
max_attempts=30
attempt=0
while [ $attempt -lt $max_attempts ]; do
    if docker exec event-ticketing-postgres pg_isready -U postgres &> /dev/null; then
        echo "PostgreSQL is ready!"
        break
    fi
    attempt=$((attempt + 1))
    sleep 1
done

if [ $attempt -eq $max_attempts ]; then
    echo "WARNING: PostgreSQL may not be ready yet"
fi

# Start Redis
echo ""
echo "Starting Redis..."
if docker ps -a --format "{{.Names}}" | grep -q "^event-ticketing-redis$"; then
    echo "Redis container exists, starting..."
    docker start event-ticketing-redis
else
    echo "Creating Redis container..."
    docker run -d \
        --name event-ticketing-redis \
        -p 6379:6379 \
        redis:7-alpine
fi

# Wait for Redis to be ready
echo "Waiting for Redis to be ready..."
sleep 3
max_attempts=10
attempt=0
while [ $attempt -lt $max_attempts ]; do
    if docker exec event-ticketing-redis redis-cli ping &> /dev/null; then
        echo "Redis is ready!"
        break
    fi
    attempt=$((attempt + 1))
    sleep 1
done

if [ $attempt -eq $max_attempts ]; then
    echo "WARNING: Redis may not be ready yet"
fi

echo ""
echo "=== Setup Complete ==="
echo "PostgreSQL: localhost:5432"
echo "Redis: localhost:6379"
echo ""
echo "You can now run:"
echo "  Backend:  ./scripts/start-backend.sh"
echo "  Frontend: ./scripts/start-frontend.sh"


