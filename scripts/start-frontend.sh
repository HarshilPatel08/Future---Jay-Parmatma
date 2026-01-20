#!/bin/bash
# Bash script to start frontend locally
# Usage: ./scripts/start-frontend.sh

echo "=== Starting Event Ticketing Platform Frontend ==="

# Set environment variables
export NODE_ENV=development
export NEXT_PUBLIC_API_URL=http://localhost:5134

echo ""
echo "Starting Next.js development server..."
echo "Frontend will be available at: http://localhost:3000"
echo "API URL: $NEXT_PUBLIC_API_URL"
echo ""
echo "Press Ctrl+C to stop"

# Change to frontend directory and run
cd frontend
npm run dev


