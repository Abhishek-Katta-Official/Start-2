import { deflateSync } from 'node:zlib';

export interface PortraitPalette {
  top: [number, number, number];
  bottom: [number, number, number];
  garment: [number, number, number];
}

export const portraitPalettes: readonly PortraitPalette[] = [
  { top: [122, 31, 61], bottom: [43, 10, 26], garment: [191, 148, 69] },
  { top: [15, 94, 97], bottom: [10, 47, 51], garment: [229, 197, 126] },
  { top: [38, 53, 122], bottom: [13, 19, 48], garment: [244, 232, 206] },
  { top: [168, 123, 45], bottom: [92, 52, 20], garment: [122, 31, 61] },
];

const width = 300;
const height = 375;
const skin: [number, number, number] = [214, 170, 132];
const gold: [number, number, number] = [191, 148, 69];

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

function colourAt(x: number, y: number, palette: PortraitPalette): [number, number, number] {
  if (x < 8 || y < 8 || x >= width - 8 || y >= height - 8) return gold;
  if ((x - 150) ** 2 + (y - 150) ** 2 <= 62 ** 2) return skin;
  if (((x - 150) / 140) ** 2 + ((y - 390) / 150) ** 2 <= 1) return palette.garment;
  const t = y / height;
  return palette.top.map((value, index) => Math.round(value + (palette.bottom[index] - value) * t)) as [number, number, number];
}

export function createPortraitPng(palette: PortraitPalette) {
  const raw = Buffer.alloc((width * 3 + 1) * height);
  for (let y = 0; y < height; y += 1) {
    raw[y * (width * 3 + 1)] = 0;
    for (let x = 0; x < width; x += 1) colourAt(x, y, palette).forEach((value, index) => (raw[y * (width * 3 + 1) + 1 + x * 3 + index] = value));
  }
  const header = Buffer.alloc(13);
  header.writeUInt32BE(width, 0);
  header.writeUInt32BE(height, 4);
  header.set([8, 2, 0, 0, 0], 8);
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', header), chunk('IDAT', deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
}
