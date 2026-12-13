import { demoSettings } from '../../support/demoSettings';

export interface RawResponse<T = any> {
  status: number;
  body: T;
  headers: Headers;
}

export interface RawCall {
  method?: string;
  token?: string;
  body?: unknown;
}

export async function rawApi<T = any>(path: string, { method = 'GET', token, body }: RawCall = {}): Promise<RawResponse<T>> {
  const response = await fetch(`${demoSettings.apiUrl}/api/${path}`, {
    method,
    headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) },
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  const text = await response.text();
  let parsed: any = null;
  try {
    parsed = text ? JSON.parse(text) : null;
  } catch {
    parsed = text;
  }
  return { status: response.status, body: parsed, headers: response.headers };
}

export async function okApi<T = any>(path: string, call: RawCall = {}): Promise<T> {
  const response = await rawApi<T>(path, call);
  if (response.status >= 300) throw new Error(`${call.method ?? 'GET'} ${path} -> ${response.status} ${JSON.stringify(response.body).slice(0, 400)}`);
  return response.body;
}
