import { sessionStore } from '../session/sessionStore';

export function buildRequestHeaders(init?: RequestInit): HeadersInit {
  const accessToken = sessionStore.read()?.accessToken;
  return {
    Accept: 'application/json',
    ...(init?.body ? { 'Content-Type': 'application/json' } : {}),
    ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    ...init?.headers,
  };
}
