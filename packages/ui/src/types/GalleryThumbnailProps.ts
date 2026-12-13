import type { ProfileMedia } from '@matrimony/api-client';

export interface GalleryThumbnailProps {
  photo: ProfileMedia;
  size: number;
  label: string;
  onPress: () => void;
}
