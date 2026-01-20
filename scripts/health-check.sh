#!/bin/bash
# Health check script for all services
# Usage: ./scripts/health-check.sh <environment>

set -e

ENVIRONMENT="${1:-staging}"
BASE_URL=""

case $ENVIRONMENT in
  staging)
    BASE_URL="https://staging-api.eventticketingplatform.com"
    ;;
  production)
    BASE_URL="https://api.eventticketingplatform.com"
    ;;
  local)
    BASE_URL="http://localhost:5001"
    ;;
  *)
    echo "Unknown environment: $ENVIRONMENT"
    exit 1
    ;;
esac

echo "Health checking services in $ENVIRONMENT environment..."
echo "Base URL: $BASE_URL"
echo ""

# Check API health
check_health() {
  local service=$1
  local endpoint=$2
  
  echo -n "Checking $service... "
  response=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL$endpoint" || echo "000")
  
  if [ "$response" == "200" ]; then
    echo "✓ Healthy"
    return 0
  else
    echo "✗ Unhealthy (HTTP $response)"
    return 1
  fi
}

# Check all services
failed=0

check_health "Auth API" "/api/auth/health" || failed=$((failed + 1))
check_health "Events API" "/api/events/health" || failed=$((failed + 1))
check_health "Bookings API" "/api/bookings/health" || failed=$((failed + 1))
check_health "Payments API" "/api/payments/health" || failed=$((failed + 1))
check_health "Notifications API" "/api/notifications/health" || failed=$((failed + 1))

echo ""
if [ $failed -eq 0 ]; then
  echo "All services are healthy ✓"
  exit 0
else
  echo "$failed service(s) are unhealthy ✗"
  exit 1
fi


