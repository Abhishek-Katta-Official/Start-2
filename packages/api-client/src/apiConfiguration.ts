import type { ClientPlatform } from './types/ClientPlatform';

let baseUrl = 'http://localhost:5001';
let clientPlatform: ClientPlatform = 'web';

export function configureApiBaseUrl(url: string) {
  baseUrl = url.replace(/\/$/, '');
}

export function readApiBaseUrl(): string {
  return baseUrl;
}

export function configureClientPlatform(platform: ClientPlatform) {
  clientPlatform = platform;
}

export function readClientPlatform(): ClientPlatform {
  return clientPlatform;
}
