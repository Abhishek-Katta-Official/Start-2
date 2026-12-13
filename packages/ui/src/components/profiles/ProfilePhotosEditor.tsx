import { toInitials } from '../../helpers/toInitials';
import { useProfileManagement } from '../../hooks/useProfileManagement';
import { useProfilePhotos } from '../../hooks/useProfilePhotos';
import type { ProfilePhotosEditorProps } from '../../types/ProfilePhotosEditorProps';
import { ChangeError } from '../members/ChangeError';
import { ProfileGalleryCard } from './ProfileGalleryCard';
import { ProfilePhotoCard } from './ProfilePhotoCard';

export function ProfilePhotosEditor({ api, cacheKey }: ProfilePhotosEditorProps) {
  const management = useProfileManagement(api, cacheKey);
  const photos = useProfilePhotos(management);
  const basic = management.profile.data?.basic;
  return (
    <>
      <ProfilePhotoCard photos={photos} initials={toInitials(basic?.firstName, basic?.lastName)} />
      <ProfileGalleryCard photos={photos} />
      <ChangeError error={management.action.error} />
    </>
  );
}
