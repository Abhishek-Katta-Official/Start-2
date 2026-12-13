import type { ProfileMedia } from '@matrimony/api-client';

export const pickPrimaryPhoto = (photos: readonly ProfileMedia[]) =>
  photos.find((photo) => photo.isPrimary && photo.mediaType !== 'Horoscope') ?? photos.find((photo) => photo.mediaType !== 'Horoscope') ?? null;
