import { refreshSession } from '../session/refreshSession';
import { sessionStore } from '../session/sessionStore';
import { buildRequestHeaders } from './buildRequestHeaders';

const send = (url: string, init?: RequestInit) => fetch(url, { ...init, credentials: 'include', headers: buildRequestHeaders(init) });

export async function sendWithRefresh(url: string, init?: RequestInit): Promise<Response> {
  const response = await send(url, init);
  const canRefresh = response.status === 401 && !!sessionStore.read() && !url.includes('/identity/refresh');
  return canRefresh && (await refreshSession()) ? send(url, init) : response;
}
