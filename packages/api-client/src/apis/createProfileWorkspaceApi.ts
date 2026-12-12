import { apiUrl } from '../apiUrl';
import { requestForm } from '../request/requestForm';
import { requestJson } from '../requestJson';
import type { EducationSection } from '../types/EducationSection';
import type { MyProfile } from '../types/MyProfile';
import type { PhotoAccessRequest } from '../types/PhotoAccessRequest';
import type { PhotoRequestDirection } from '../types/PhotoRequestDirection';
import type { ProfileDocument } from '../types/ProfileDocument';
import type { ProfileField } from '../types/ProfileField';
import type { ProfileMedia } from '../types/ProfileMedia';
import type { ProfileSectionKey } from '../types/ProfileSectionKey';
import type { ProfileVersion } from '../types/ProfileVersion';
import type { ProfileView } from '../types/ProfileView';
import type { UploadFile } from '../types/UploadFile';

const send = (method: string, body?: object, version?: number) => ({
  method,
  ...(body ? { body: JSON.stringify(body) } : {}),
  ...(version ? { headers: { 'If-Match': `"${version}"` } } : {}),
});

export const createProfileWorkspaceApi = (base: string) => {
  const url = (path = '') => apiUrl(`${base}${path}`);
  return {
    read: () => requestJson<MyProfile>(url()),
    create: (profileFor: string) => requestJson<MyProfile>(url(), send('POST', { profileFor })),
    saveSection: (section: ProfileSectionKey, body: object, version?: number) => requestJson<MyProfile>(url(`/${section}`), send('PUT', body, version)),
    addEducation: (body: EducationSection) => requestJson<MyProfile>(url('/education'), send('POST', body)),
    updateEducation: (id: string, body: EducationSection) => requestJson<MyProfile>(url(`/education/${id}`), send('PUT', body)),
    removeEducation: (id: string) => requestJson<MyProfile>(url(`/education/${id}`), send('DELETE')),
    submit: () => requestJson<MyProfile>(url('/submit'), send('POST')),
    publish: () => requestJson<MyProfile>(url('/publish'), send('POST')),
    unpublish: (reason: string | null) => requestJson<MyProfile>(url('/unpublish'), send('POST', { reason })),
    archive: () => requestJson<MyProfile>(url('/archive'), send('POST')),
    restoreArchived: () => requestJson<MyProfile>(url('/restore'), send('POST')),
    listVersions: () => requestJson<ProfileVersion[]>(url('/versions')),
    restoreVersion: (versionNumber: number) => requestJson<MyProfile>(url(`/versions/${versionNumber}/restore`), send('POST')),
    preview: () => requestJson<ProfileView>(url('/preview')),
    listFields: () => requestJson<ProfileField[]>(url('/configuration')),
    listPhotos: () => requestJson<ProfileMedia[]>(url('/photos')),
    uploadPhoto: (file: UploadFile, fileName: string, kind?: string) => requestForm<ProfileMedia>(url('/photos'), file, fileName, kind),
    setPrimaryPhoto: (mediaId: string) => requestJson<ProfileMedia[]>(url(`/photos/${mediaId}/primary`), send('POST')),
    changePhotoVisibility: (mediaId: string, visibility: string) => requestJson<ProfileMedia>(url(`/photos/${mediaId}/visibility`), send('PUT', { visibility })),
    reorderPhotos: (mediaIds: string[]) => requestJson<ProfileMedia[]>(url('/photos/reorder'), send('POST', { mediaIds })),
    deletePhoto: (mediaId: string) => requestJson<ProfileMedia[]>(url(`/photos/${mediaId}`), send('DELETE')),
    listDocuments: () => requestJson<ProfileDocument[]>(url('/documents')),
    uploadDocument: (file: UploadFile, fileName: string, kind?: string) => requestForm<ProfileDocument>(url('/documents'), file, fileName, kind),
    deleteDocument: (documentId: string) => requestJson<ProfileDocument[]>(url(`/documents/${documentId}`), send('DELETE')),
    listPhotoRequests: (direction: PhotoRequestDirection, status?: string) =>
      requestJson<PhotoAccessRequest[]>(url(`/photo-requests?direction=${direction}${status ? `&status=${status}` : ''}`)),
    requestPhotos: (profileId: string) => requestJson<PhotoAccessRequest>(url('/photo-requests'), send('POST', { profileId })),
    decidePhotoRequest: (requestId: string, decision: 'approve' | 'decline' | 'revoke' | 'withdraw') =>
      requestJson<PhotoAccessRequest>(url(`/photo-requests/${requestId}/${decision}`), send('POST')),
  };
};
