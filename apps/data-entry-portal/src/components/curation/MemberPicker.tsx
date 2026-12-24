import { FormCard, Notice, PremiumButton } from '@matrimony/ui';
import type { MemberPickerProps } from '../../types/MemberPickerProps';

export function MemberPicker({ members, selectedUserId, onSelect }: MemberPickerProps) {
  return (
    <FormCard title="Choose a member" subtitle="Your assigned members with a published profile.">
      {members.length === 0 && <Notice tone="info" title="No published assigned members yet" message="Members appear here once their profile is published." />}
      {members.map((member) => (
        <PremiumButton
          key={member.userId}
          label={`${member.name} · ${member.meta}`}
          variant={member.userId === selectedUserId ? 'primary' : 'secondary'}
          onPress={() => onSelect(member.userId)}
        />
      ))}
    </FormCard>
  );
}
