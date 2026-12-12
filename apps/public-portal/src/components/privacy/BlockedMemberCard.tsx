import { ActionRow, FormCard, Notice } from '@matrimony/ui';
import type { BlockedMemberCardProps } from '../../types/BlockedMemberCardProps';

export function BlockedMemberCard({ member, isConfirming, onAsk, onConfirm, onCancel }: BlockedMemberCardProps) {
  return (
    <FormCard title={member.name} subtitle={member.blockedOnLabel}>
      {isConfirming ? (
        <>
          <Notice tone="warning" title={`Unblock ${member.name}?`} message="They will be able to find your profile, send you interests and message you again, depending on your other privacy settings." />
          <ActionRow actions={[{ label: 'Unblock', onPress: onConfirm }, { label: 'Keep blocked', onPress: onCancel, variant: 'secondary' }]} />
        </>
      ) : (
        <ActionRow actions={[{ label: 'Unblock', onPress: onAsk, variant: 'secondary' }]} />
      )}
    </FormCard>
  );
}
