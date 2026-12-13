import type { ProfileWorkspaceApi } from '@matrimony/api-client';
import { pickUploadFile } from './pickUploadFile';

export const photoUploadTypes = ['image/jpeg', 'image/png', 'image/webp'];

export const uploadPickedPhoto = async (api: ProfileWorkspaceApi, kind: 'ProfilePhoto' | 'GalleryPhoto') => {
  const picked = await pickUploadFile(photoUploadTypes);
  const uploaded = picked ? await api.uploadPhoto(picked.file, picked.name, kind) : null;
  return uploaded && kind === 'ProfilePhoto' ? api.setPrimaryPhoto(uploaded.id) : uploaded;
};
