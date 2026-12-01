import { buildRequestHeaders } from './request/buildRequestHeaders';
import { clearSessionWhenUnauthorized } from './request/clearSessionWhenUnauthorized';
import { readJsonBody } from './request/readJsonBody';
import { toApiError } from './request/toApiError';

export async function requestJson<TResponse>(url: string, init?: RequestInit): Promise<TResponse> {
  const response = await fetch(url, { ...init, headers: buildRequestHeaders(init) });
  clearSessionWhenUnauthorized(response);
  if (!response.ok) throw await toApiError(response);
  return readJsonBody<TResponse>(response);
}
