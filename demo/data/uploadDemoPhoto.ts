import { demoSettings } from '../support/demoSettings';
import { createPortraitPng, portraitPalettes } from './portraitPng';

interface UploadedPhoto {
  id: string;
}

const headersFor = (token: string) => ({ Authorization: `Bearer ${token}` });

async function upload(token: string, kind: string, paletteIndex: number) {
  const form = new FormData();
  form.append('file', new Blob([createPortraitPng(portraitPalettes[paletteIndex % portraitPalettes.length])], { type: 'image/png' }), `${kind.toLowerCase()}-${paletteIndex}.png`);
  form.append('kind', kind);
  const response = await fetch(`${demoSettings.apiUrl}/api/profiles/me/photos`, { method: 'POST', headers: headersFor(token), body: form });
  return (await response.json()) as UploadedPhoto;
}

export async function uploadDemoPhoto(token: string, adminToken?: string, seed = 0) {
  const listed = await fetch(`${demoSettings.apiUrl}/api/profiles/me/photos`, { headers: headersFor(token) });
  if (listed.ok && ((await listed.json()) as unknown[]).length > 0) return;
  const photos = [await upload(token, 'ProfilePhoto', seed), await upload(token, 'GalleryPhoto', seed + 1), await upload(token, 'GalleryPhoto', seed + 2)];
  if (!adminToken) return;
  for (const photo of photos) await fetch(`${demoSettings.apiUrl}/api/profiles/photos/${photo.id}/approve`, { method: 'POST', headers: headersFor(adminToken) });
}
