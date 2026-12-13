import { demoSettings } from '../support/demoSettings';

const portraitPng = 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mN0b+j/DwADhgGAWjR9awAAAABJRU5ErkJggg==';

export async function uploadDemoPhoto(token: string) {
  const form = new FormData();
  form.append('file', new Blob([Buffer.from(portraitPng, 'base64')], { type: 'image/png' }), 'portrait.png');
  form.append('kind', 'ProfilePhoto');
  const listed = await fetch(`${demoSettings.apiUrl}/api/profiles/me/photos`, { headers: { Authorization: `Bearer ${token}` } });
  if (listed.ok && ((await listed.json()) as unknown[]).length > 0) return;
  await fetch(`${demoSettings.apiUrl}/api/profiles/me/photos`, { method: 'POST', headers: { Authorization: `Bearer ${token}` }, body: form });
}
