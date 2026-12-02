import type { ProfileMedia } from '@matrimony/api-client';

export interface ProtectedPhotoProps {
  photo: ProfileMedia;
  isSelected?: boolean;
  onPress?: () => void;
}
