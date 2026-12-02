import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { profilesApi, type ProfileDocument } from '@matrimony/api-client';
import { openDataUrl } from '../helpers/openDataUrl';
import { pickUploadFile } from '../helpers/pickUploadFile';
import type { ProfileManagement } from '../types/ProfileManagement';

export function useProfileDocuments(management: ProfileManagement) {
  const { api, run } = management;
  const documents = useQuery({ queryKey: ['profile-workspace', management.cacheKey, 'documents'], queryFn: api.listDocuments });
  const [selected, setSelected] = useState<ProfileDocument | null>(null);
  const [kind, setKind] = useState<string[]>(['Education']);
  const refresh = (work: () => Promise<unknown>) => run(() => work().then(() => documents.refetch()));
  return {
    documents, selected, setSelected, kind, setKind,
    upload: () => refresh(async () => { const picked = await pickUploadFile(['application/pdf', 'image/jpeg', 'image/png']); if (picked) await api.uploadDocument(picked.file, picked.name, kind[0]); }),
    open: (document: ProfileDocument) => run(() => profilesApi.readFile(document.contentPath).then(openDataUrl)),
    remove: (document: ProfileDocument) => refresh(() => api.deleteDocument(document.id).then(() => setSelected(null))),
  };
}
