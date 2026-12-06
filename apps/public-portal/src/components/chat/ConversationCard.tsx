import { ActionRow, FormCard, Notice } from '@matrimony/ui';
import { describeConversationMeta, describeConversationPreview } from '../../mappers/chatMapper';
import type { ConversationCardProps } from '../../types/ConversationCardProps';

export function ConversationCard({ conversation, name, onOpen }: ConversationCardProps) {
  return (
    <FormCard title={name} subtitle={describeConversationMeta(conversation)}>
      <Notice tone={conversation.unreadCount > 0 ? 'success' : 'info'} title={describeConversationPreview(conversation)} />
      <ActionRow actions={[{ label: conversation.unreadCount > 0 ? 'Read' : 'Open', onPress: () => onOpen(conversation.id) }]} />
    </FormCard>
  );
}
