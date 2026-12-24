import { Fragment } from 'react';
import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { SkinTransition } from '@matrimony/ui';
import { findNewestIncomingSequence } from '../../helpers/findNewestIncomingSequence';
import { useOpenedAtSequence } from '../../hooks/useOpenedAtSequence';
import type { ChatMessageListProps } from '../../types/ChatMessageListProps';
import { ChatMessageBubble } from './ChatMessageBubble';
import { NewMessageAnnouncer } from './NewMessageAnnouncer';

export function ChatMessageList({ page, onDelete, deliveryStateOf }: ChatMessageListProps) {
  const openedAt = useOpenedAtSequence(page?.lastSequence);
  const messages = page?.messages ?? [];
  return (
    <View style={styles.messages}>
      {messages.map((message) => {
        const bubble = <ChatMessageBubble message={message} onDelete={onDelete} deliveryState={deliveryStateOf(message)} />;
        return message.sequence > openedAt ? (
          <SkinTransition key={message.id} transitionKey={message.id} variant="tab">
            {bubble}
          </SkinTransition>
        ) : (
          <Fragment key={message.id}>{bubble}</Fragment>
        );
      })}
      <NewMessageAnnouncer sequence={findNewestIncomingSequence(messages, openedAt)} />
    </View>
  );
}

const styles = StyleSheet.create({
  messages: { gap: spacing.sm },
});
