import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import type { ProfileMedia } from '@matrimony/api-client';
import { pickPrimaryPhoto } from '../helpers/pickPrimaryPhoto';
import { uploadPickedPhoto } from '../helpers/uploadPickedPhoto';
import type { ProfileManagement } from '../types/ProfileManagement';

export function useProfilePhotos(management: ProfileManagement) {
  const { api, run } = management;
  const photos = useQuery({ queryKey: ['profile-workspace', management.cacheKey, 'photos', management.profile.data?.versionNumber], queryFn: api.listPhotos });
  const [selected, setSelected] = useState<ProfileMedia | null>(null);
  const refresh = (work: () => Promise<unknown>) => run(() => work().then(() => photos.refetch()));
  return {
    photos, selected, setSelected,
    primary: pickPrimaryPhoto(photos.data ?? []),
    gallery: (photos.data ?? []).filter((photo) => photo.mediaType !== 'Horoscope'),
    uploadProfilePhoto: () => refresh(() => uploadPickedPhoto(api, 'ProfilePhoto')),
    uploadGalleryPhoto: () => refresh(() => uploadPickedPhoto(api, 'GalleryPhoto')),
    makePrimary: (photo: ProfileMedia) => refresh(() => api.setPrimaryPhoto(photo.id)),
    changeVisibility: (photo: ProfileMedia, visibility: string) => refresh(() => api.changePhotoVisibility(photo.id, visibility).then(setSelected)),
    remove: (photo: ProfileMedia) => refresh(() => api.deletePhoto(photo.id).then(() => setSelected(null))),
  };
}
