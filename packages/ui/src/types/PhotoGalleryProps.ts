import type { ProfileMedia } from '@matrimony/api-client';

export interface PhotoGalleryProps {
  title: string;
  photos: readonly ProfileMedia[];
  emptyMessage: string;
}
