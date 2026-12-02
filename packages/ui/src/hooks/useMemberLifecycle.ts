import type { MemberDetails } from '@matrimony/api-client';
import { memberManagementApi } from '@matrimony/api-client';
import { emptyReason, toReasonCode } from '../mappers/memberFormMapper';
import { mapLifecycleActions } from '../mappers/memberWorkspaceMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';

export function useMemberLifecycle(details: MemberDetails) {
  const form = useFormState(emptyReason);
  const change = useMemberChange();
  const apply = (path: string) => change.run(() => memberManagementApi.applyAction(details.member.id, path, { reasonCode: toReasonCode(form.values.reasonCode) || 'STAFF_ACTION', remarks: form.values.remarks || null }));
  return { form, change, actions: mapLifecycleActions(details, apply) };
}
