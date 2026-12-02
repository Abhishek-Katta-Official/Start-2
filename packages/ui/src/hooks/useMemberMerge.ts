import { useState } from 'react';
import { memberManagementApi, type MergePreview } from '@matrimony/api-client';
import { emptyReason } from '../mappers/memberFormMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';

export function useMemberMerge(memberId: string) {
  const form = useFormState(emptyReason);
  const [preview, setPreview] = useState<MergePreview | null>(null);
  const change = useMemberChange();
  return {
    form, preview, change,
    loadPreview: () => change.run(() => memberManagementApi.readByNumber(form.values.target.trim()).then((target) => memberManagementApi.previewMerge(memberId, target.member.id)).then(setPreview)),
    merge: (target: string) => change.run(() => memberManagementApi.merge(memberId, { targetMemberId: target, reason: form.values.remarks, confirm: true }).then(() => setPreview(null))),
  };
}
