import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { ProfileDocument } from '../types/ProfileDocument';
import type { ProfileMedia } from '../types/ProfileMedia';

const post = (body?: object) => ({ method: 'POST', ...(body ? { body: JSON.stringify(body) } : {}) });

export const profileModerationApi = {
  listPhotoQueue: () => requestJson<ProfileMedia[]>(apiUrl('profiles/photos/review-queue')),
  approvePhoto: (mediaId: string) => requestJson<ProfileMedia>(apiUrl(`profiles/photos/${mediaId}/approve`), post()),
  rejectPhoto: (mediaId: string, reason: string) => requestJson<ProfileMedia>(apiUrl(`profiles/photos/${mediaId}/reject`), post({ reason })),
  listDocumentQueue: () => requestJson<ProfileDocument[]>(apiUrl('profiles/documents/review-queue')),
  approveDocument: (documentId: string) => requestJson<ProfileDocument>(apiUrl(`profiles/documents/${documentId}/approve`), post()),
  rejectDocument: (documentId: string, reason: string) => requestJson<ProfileDocument>(apiUrl(`profiles/documents/${documentId}/reject`), post({ reason })),
};
