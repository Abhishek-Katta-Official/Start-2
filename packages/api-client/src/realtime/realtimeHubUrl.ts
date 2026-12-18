import { readApiBaseUrl } from '../apiConfiguration';

export function realtimeHubUrl(): string {
  return `${readApiBaseUrl()}/hubs/realtime`;
}
