import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { describeMessageMeta, describeMessageText } from '../../mappers/chatMapper';
import type { ChatMessageBubbleProps } from '../../types/ChatMessageBubbleProps';

export function ChatMessageBubble({ message, onDelete }: ChatMessageBubbleProps) {
  const canDelete = message.isMine && message.status === 'Sent';
  return (
    <View style={[styles.bubble, message.isMine ? styles.mine : styles.theirs]}>
      <Text style={[styles.text, message.status === 'Deleted' && styles.deleted]}>{describeMessageText(message)}</Text>
      <Text style={styles.meta}>{describeMessageMeta(message)}</Text>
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
  action: { ...typography.caption, color: colors.primary },
});
