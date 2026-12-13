import type { ProfileMedia } from '@matrimony/api-client';

export interface ProfilePortraitProps {
  photo: ProfileMedia | null;
  initials: string;
  size: number;
}
