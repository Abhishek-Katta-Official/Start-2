import type { ProfileMedia } from '@matrimony/api-client';

export interface PhotoLightboxProps {
  photos: readonly ProfileMedia[];
  index: number | null;
  onClose: () => void;
  onNext: () => void;
  onPrevious: () => void;
}
