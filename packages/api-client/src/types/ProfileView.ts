import type { EducationRecord } from './EducationRecord';
import type { PhotoAccessState } from './PhotoAccessState';
import type { ProfileMedia } from './ProfileMedia';
import type { ProfileViewSection } from './ProfileViewSection';

export interface ProfileView {
  profileId: string;
  ownerUserId: string;
  profileNumber: string;
  displayName: string;
  initials: string;
  age: number | null;
  status: string;
  headline: string | null;
  isBirthTimeUncertain: boolean;
  sections: ProfileViewSection[];
  educations: EducationRecord[];
  photos: ProfileMedia[];
  photoAccess: PhotoAccessState;
  hiddenPhotoCount: number;
  photoRequestId: string | null;
}
