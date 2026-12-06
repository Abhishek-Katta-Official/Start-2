import { ActionRow, FormCard } from '@matrimony/ui';
import type { StartChatCardProps } from '../../types/StartChatCardProps';

export function StartChatCard({ connection, onStart }: StartChatCardProps) {
  return (
    <FormCard title={connection.otherDisplayName} subtitle={[connection.otherAge, connection.otherCity, connection.otherOccupation].filter(Boolean).join(' · ')}>
      <ActionRow actions={[{ label: 'Start chat', onPress: () => onStart(connection.otherUserId), variant: 'gold' }]} />
    </FormCard>
  );
}
