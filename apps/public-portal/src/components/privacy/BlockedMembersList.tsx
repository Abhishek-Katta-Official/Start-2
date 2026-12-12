import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useBlocks } from '../../hooks/useBlocks';
import { BlockedMemberCard } from './BlockedMemberCard';
import { PrivacyLoadError } from './PrivacyLoadError';

export function BlockedMembersList() {
  const { blocks, members, unblock, confirmation } = useBlocks();
  return blocks.isPending ? (
    <ActivityIndicator color={colors.primary} accessibilityLabel="Loading blocked members" />
  ) : blocks.error ? (
    <PrivacyLoadError error={blocks.error} onRetry={() => blocks.refetch()} />
  ) : members.length === 0 ? (
    <Notice tone="info" title="You haven't blocked anyone" message="Members you block can't find you, see your profile or contact you." />
  ) : (
    <>
      {unblock.error && <Notice tone="danger" title="That member is still blocked" message={describeError(unblock.error) ?? undefined} />}
      <ResponsiveGrid>
        {members.map((member) => (
          <BlockedMemberCard
            key={member.blockedUserId}
            member={member}
            isConfirming={confirmation.pendingId === member.blockedUserId}
            onAsk={() => confirmation.ask(member.blockedUserId)}
            onConfirm={() => unblock.mutate(member.blockedUserId)}
            onCancel={confirmation.cancel}
          />
        ))}
      </ResponsiveGrid>
    </>
  );
}
