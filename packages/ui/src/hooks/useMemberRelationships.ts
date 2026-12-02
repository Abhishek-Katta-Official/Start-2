import { useState } from 'react';
import { memberManagementApi, type MemberRelationship } from '@matrimony/api-client';
import { emptyReason } from '../mappers/memberFormMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useMemberRelationships(memberId: string) {
  const relationships = useMemberRecords(memberId, 'relationships', memberManagementApi.listRelationships);
  const [selected, setSelected] = useState<MemberRelationship | null>(null);
  const form = useFormState({ ...emptyReason, kind: 'Sibling' });
  const change = useMemberChange();
  return {
    relationships, selected, setSelected, form, change,
    relate: () => change.run(() => memberManagementApi.relate(memberId, { relatedMemberNumber: form.values.target.trim(), relationshipType: form.values.kind })),
    decide: (relationship: MemberRelationship, status: string) => change.run(() => memberManagementApi.decideRelationship(memberId, relationship.id, { status, isVerified: status === 'Confirmed' ? true : null }).then(() => setSelected(null))),
  };
}
