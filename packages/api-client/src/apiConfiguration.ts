let baseUrl = 'http://localhost:5001';

export function configureApiBaseUrl(url: string) {
  baseUrl = url.replace(/\/$/, '');
}

export function readApiBaseUrl(): string {
  return baseUrl;
}
