#!/bin/bash
# Setup script for creating Kubernetes secrets
# Usage: ./scripts/setup-secrets.sh <namespace>

set -e

NAMESPACE="${1:-event-ticketing-production}"

echo "Setting up secrets for namespace: $NAMESPACE"

# Create namespace if it doesn't exist
kubectl create namespace "$NAMESPACE" --dry-run=client -o yaml | kubectl apply -f -

# Database secret
echo "Creating database secret..."
read -sp "Enter database connection string: " DB_CONNECTION
echo ""
kubectl create secret generic database-secrets \
  --from-literal=connection-string="$DB_CONNECTION" \
  --namespace="$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

# Redis secret
echo "Creating Redis secret..."
read -sp "Enter Redis connection string: " REDIS_CONNECTION
echo ""
kubectl create secret generic redis-secrets \
  --from-literal=connection-string="$REDIS_CONNECTION" \
  --namespace="$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

# JWT secret
echo "Creating JWT secret..."
read -sp "Enter JWT secret key: " JWT_SECRET
echo ""
kubectl create secret generic jwt-secrets \
  --from-literal=secret-key="$JWT_SECRET" \
  --namespace="$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

# Stripe secrets
echo "Creating Stripe secrets..."
read -sp "Enter Stripe secret key: " STRIPE_SECRET
echo ""
read -sp "Enter Stripe webhook secret: " STRIPE_WEBHOOK
echo ""
kubectl create secret generic stripe-secrets \
  --from-literal=secret-key="$STRIPE_SECRET" \
  --from-literal=webhook-secret="$STRIPE_WEBHOOK" \
  --namespace="$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

# Email secrets
echo "Creating email secrets..."
read -p "Enter SMTP host: " SMTP_HOST
read -p "Enter SMTP port: " SMTP_PORT
read -p "Enter SMTP username: " SMTP_USER
read -sp "Enter SMTP password: " SMTP_PASS
echo ""
kubectl create secret generic email-secrets \
  --from-literal=smtp-host="$SMTP_HOST" \
  --from-literal=smtp-port="$SMTP_PORT" \
  --from-literal=smtp-username="$SMTP_USER" \
  --from-literal=smtp-password="$SMTP_PASS" \
  --namespace="$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

echo "Secrets created successfully!"


