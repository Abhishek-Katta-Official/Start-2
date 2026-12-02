import { sessionStore } from '../session/sessionStore';
import { platformHeaders } from './platformHeaders';

export function buildRequestHeaders(init?: RequestInit): HeadersInit {
  const accessToken = sessionStore.read()?.accessToken;
  return {
    Accept: 'application/json',
    ...(init?.body && !(init.body instanceof FormData) ? { 'Content-Type': 'application/json' } : {}),
    ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    ...platformHeaders(),
    ...init?.headers,
  };
}
