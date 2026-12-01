import { readJsonBody } from './request/readJsonBody';
import { sendWithRefresh } from './request/sendWithRefresh';
import { toApiError } from './request/toApiError';

export async function requestJson<TResponse>(url: string, init?: RequestInit): Promise<TResponse> {
  const response = await sendWithRefresh(url, init);
  if (!response.ok) throw await toApiError(response);
  return readJsonBody<TResponse>(response);
}
