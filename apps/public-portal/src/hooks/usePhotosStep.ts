import { useQuery } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';

export function usePhotosStep() {
  const photos = useQuery({ queryKey: ['profile-workspace', 'me', 'photos', 'wizard'], queryFn: profilesApi.mine.listPhotos });
  return { hasPhoto: (photos.data ?? []).some((photo) => photo.mediaType !== 'Horoscope' && photo.approvalStatus !== 'Rejected') };
}
