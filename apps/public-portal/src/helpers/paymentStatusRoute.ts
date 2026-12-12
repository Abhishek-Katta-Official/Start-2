import type { Href } from 'expo-router';

export const paymentStatusRoute = (orderNumber: string) => `/payments/return?order=${encodeURIComponent(orderNumber)}` as Href;
