import { demoSettings } from '../support/demoSettings';
import { DemoApiError } from './DemoApiError';

export interface ApiCall {
  method?: string;
  token?: string;
  body?: unknown;
}

function buildRequest({ method = 'GET', token, body }: ApiCall): RequestInit {
  return {
    method,
    headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) },
    body: body === undefined ? undefined : JSON.stringify(body),
  };
}

export async function callApi<T>(path: string, call: ApiCall = {}): Promise<T> {
  const response = await fetch(`${demoSettings.apiUrl}/api/${path}`, buildRequest(call));
  const text = await response.text();
  const payload = text ? JSON.parse(text) : null;
  if (!response.ok) throw new DemoApiError(response.status, payload?.code ?? '', `${call.method ?? 'GET'} ${path} -> ${response.status} ${payload?.code ?? ''} ${payload?.detail ?? payload?.title ?? ''}`);
  return payload as T;
}
