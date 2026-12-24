import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { NotificationCategoryCardProps } from '../../types/NotificationCategoryCardProps';
import { NotificationChannelSwitch } from './NotificationChannelSwitch';

export function NotificationCategoryCard({ category, onToggle }: NotificationCategoryCardProps) {
  return (
    <View style={styles.card}>
      <View style={styles.heading}>
        <Text accessibilityRole="header" style={styles.title}>{category.title}</Text>
        <Text style={styles.description}>{category.description}</Text>
      </View>
      {category.choices.map((choice) => (
        <NotificationChannelSwitch key={choice.key} choice={choice} onToggle={onToggle} />
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flexGrow: 1, gap: spacing.xs, padding: spacing.md, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.background },
  heading: { gap: spacing.xxs },
  title: { ...typography.title, color: colors.primaryDark },
  description: { ...typography.caption, color: colors.mutedText },
});
