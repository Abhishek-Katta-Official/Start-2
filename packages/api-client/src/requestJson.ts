import { ApiError } from './ApiError';
import { sessionStore } from './session/sessionStore';
import type { ProblemBody } from './types/ProblemBody';

export async function requestJson<TResponse>(url: string, init?: RequestInit): Promise<TResponse> {
  const accessToken = sessionStore.read()?.accessToken;
  const response = await fetch(url, {
    ...init,
    headers: {
      Accept: 'application/json',
      ...(init?.body ? { 'Content-Type': 'application/json' } : {}),
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
      ...init?.headers,
    },
  });

  if (response.status === 401) {
    sessionStore.clear();
  }

  if (!response.ok) {
    const problem = (await response.json().catch(() => ({}))) as ProblemBody;
    throw new ApiError(
      response.status,
      problem.code ?? `http.${response.status}`,
      problem.title ?? (response.status === 403 ? 'You do not have access to this.' : `Request failed with status ${response.status}`),
      problem.details ?? [],
    );
  }

  const text = await response.text();
  return (text ? JSON.parse(text) : null) as TResponse;
}
