'use client';

import { loadStripe, Stripe } from '@stripe/stripe-js';

let stripePromise: Promise<Stripe | null>;

export const getStripe = (): Promise<Stripe | null> => {
  if (!stripePromise) {
    const publishableKey = process.env.NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY;
    if (!publishableKey) {
      throw new Error('NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY is not set');
    }
    stripePromise = loadStripe(publishableKey);
  }
  return stripePromise;
};

export interface CheckoutSessionData {
  clientSecret: string;
  paymentIntentId: string;
}

export async function redirectToCheckout(clientSecret: string): Promise<void> {
  const stripe = await getStripe();
  if (!stripe) {
    throw new Error('Stripe failed to initialize');
  }

  const { error } = await stripe.redirectToCheckout({
    sessionId: clientSecret, // If using Checkout Sessions
    // OR use confirmPayment for Payment Intents:
    // clientSecret: clientSecret,
  });

  if (error) {
    throw new Error(error.message);
  }
}

export async function confirmPayment(clientSecret: string): Promise<void> {
  const stripe = await getStripe();
  if (!stripe) {
    throw new Error('Stripe failed to initialize');
  }

  const { error } = await stripe.confirmPayment({
    clientSecret,
    returnUrl: `${window.location.origin}/payments/success`,
  });

  if (error) {
    throw new Error(error.message);
  }
}


