import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { memberAdministrationApi, memberKeys, memberManagementApi, type MemberTagAssignment } from '@matrimony/api-client';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useMemberTags(memberId: string) {
  const assignments = useMemberRecords(memberId, 'tags', memberManagementApi.listTags);
  const catalogue = useQuery({ queryKey: memberKeys.administration('tags'), queryFn: memberAdministrationApi.listTags });
  const [selected, setSelected] = useState<MemberTagAssignment | null>(null);
  const change = useMemberChange();
  return {
    assignments, catalogue, selected, setSelected, change,
    assign: (tagName: string) => change.run(() => memberManagementApi.assignTag(memberId, catalogue.data?.find((tag) => tag.name === tagName)?.id ?? '')),
    remove: (assignment: MemberTagAssignment) => change.run(() => memberManagementApi.removeTag(memberId, assignment.id).then(() => setSelected(null))),
  };
}
