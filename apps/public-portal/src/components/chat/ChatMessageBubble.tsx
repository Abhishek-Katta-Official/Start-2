import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { describeMessageLabel, describeMessageMeta, describeMessageText } from '../../mappers/chatMapper';
import type { ChatMessageBubbleProps } from '../../types/ChatMessageBubbleProps';

export function ChatMessageBubble({ message, onDelete, deliveryState }: ChatMessageBubbleProps) {
  const canDelete = message.isMine && message.status === 'Sent';
  return (
    <View style={[styles.bubble, message.isMine ? styles.mine : styles.theirs]} accessible accessibilityLabel={describeMessageLabel(message, deliveryState)}>
      <Text style={[styles.text, message.status === 'Deleted' && styles.deleted]}>{describeMessageText(message)}</Text>
      <Text style={styles.meta}>{describeMessageMeta(message)}</Text>
      {deliveryState && <Text style={styles.delivery}>{deliveryState}</Text>}
      {canDelete && (
        <Pressable accessibilityRole="button" onPress={() => onDelete(message.id)}>
          <Text style={styles.action}>Delete</Text>
        </Pressable>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  bubble: { maxWidth: '80%', padding: spacing.sm, borderRadius: radius.md, gap: spacing.xxs },
  mine: { alignSelf: 'flex-end', backgroundColor: colors.primaryLight },
  theirs: { alignSelf: 'flex-start', backgroundColor: colors.surfaceMuted },
  text: { ...typography.body, color: colors.text },
  deleted: { color: colors.mutedText, fontStyle: 'italic' },
  meta: { ...typography.caption, color: colors.mutedText },
  delivery: { ...typography.caption, color: colors.mutedText, alignSelf: 'flex-end' },
  action: { ...typography.caption, color: colors.primary },
});
