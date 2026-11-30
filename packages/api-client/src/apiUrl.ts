import { readApiBaseUrl } from './apiConfiguration';

export function apiUrl(path: string): string {
  return `${readApiBaseUrl()}/api/${path}`;
}
