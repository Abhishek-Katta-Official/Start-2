import { deflateSync } from 'node:zlib';
import { demoSettings } from '../../support/demoSettings';
import { adminToken, type QaPerson } from './qaPeople';
import { okApi } from './rawApi';

const crcTable = Array.from({ length: 256 }, (_, n) => {
  let c = n;
  for (let k = 0; k < 8; k += 1) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1;
  return c >>> 0;
});

function crc32(buffer: Buffer) {
  let crc = 0xffffffff;
  for (const byte of buffer) crc = crcTable[(crc ^ byte) & 0xff] ^ (crc >>> 8);
  return (crc ^ 0xffffffff) >>> 0;
}

function chunk(type: string, data: Buffer) {
  const length = Buffer.alloc(4);
  length.writeUInt32BE(data.length);
  const body = Buffer.concat([Buffer.from(type, 'ascii'), data]);
  const crc = Buffer.alloc(4);
  crc.writeUInt32BE(crc32(body));
  return Buffer.concat([length, body, crc]);
}

export function makePng(width: number, height: number, rgb: [number, number, number]) {
  const header = Buffer.alloc(13);
  header.writeUInt32BE(width, 0);
  header.writeUInt32BE(height, 4);
  header.set([8, 2, 0, 0, 0], 8);
  const row = Buffer.concat([Buffer.from([0]), Buffer.from(Array.from({ length: width }, () => rgb).flat())]);
  const pixels = Buffer.concat(Array.from({ length: height }, () => row));
  return Buffer.concat([Buffer.from([0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a]), chunk('IHDR', header), chunk('IDAT', deflateSync(pixels)), chunk('IEND', Buffer.alloc(0))]);
}

export interface QaPhoto {
  id: string;
  visibility: string;
}

export async function uploadApprovedPhoto(owner: QaPerson, visibility: 'Public' | 'Registered' | 'Matches' | 'OnRequest' | 'Private', rgb: [number, number, number]): Promise<QaPhoto> {
  const form = new FormData();
  form.append('file', new Blob([makePng(400, 400, rgb)], { type: 'image/png' }), `qa-${visibility}.png`);
  form.append('kind', 'GalleryPhoto');
  const response = await fetch(`${demoSettings.apiUrl}/api/profiles/me/photos`, { method: 'POST', headers: { Authorization: `Bearer ${await owner.token()}` }, body: form });
  if (!response.ok) throw new Error(`Photo upload -> ${response.status} ${(await response.text()).slice(0, 300)}`);
  const media = (await response.json()) as { id: string };
  await okApi(`profiles/photos/${media.id}/approve`, { method: 'POST', token: await adminToken() });
  await okApi(`profiles/me/photos/${media.id}/visibility`, { method: 'PUT', token: await owner.token(), body: { visibility } });
  return { id: media.id, visibility };
}

export async function readPhotoContentStatus(mediaId: string, token: string) {
  const response = await fetch(`${demoSettings.apiUrl}/api/profiles/photos/${mediaId}/content`, { headers: { Authorization: `Bearer ${token}` } });
  const text = response.headers.get('content-type')?.includes('json') ? await response.text() : '';
  return { status: response.status, code: text ? (JSON.parse(text).code as string | undefined) : undefined };
}
