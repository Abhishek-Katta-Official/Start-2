import { toInitials } from '../../helpers/toInitials';
import { useProfilePhotos } from '../../hooks/useProfilePhotos';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { PhotoRequestInbox } from './PhotoRequestInbox';
import { ProfileGalleryCard } from './ProfileGalleryCard';
import { ProfilePhotoCard } from './ProfilePhotoCard';

export function ProfilePhotosPanel({ management }: ProfilePanelProps) {
  const photos = useProfilePhotos(management);
  const basic = management.profile.data?.basic;
  return (
    <>
      <ProfilePhotoCard photos={photos} initials={toInitials(basic?.firstName, basic?.lastName)} />
      <ProfileGalleryCard photos={photos} />
      <PhotoRequestInbox api={management.api} cacheKey={management.cacheKey} />
    </>
  );
}
