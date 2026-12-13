import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { NoticeProps } from '../../types/NoticeProps';

const tones = {
  info: { background: colors.surfaceMuted, accent: colors.info },
  success: { background: colors.surfaceMuted, accent: colors.success },
  warning: { background: colors.goldLight, accent: colors.warning },
  danger: { background: colors.primaryLight, accent: colors.danger },
} as const;

export function Notice({ tone, title, message, items }: NoticeProps) {
  return (
    <View accessibilityRole="alert" style={[styles.notice, { backgroundColor: tones[tone].background, borderLeftColor: tones[tone].accent }]}>
      <Text style={[styles.title, { color: tones[tone].accent }]}>{title}</Text>
      {message && <Text style={styles.message}>{message}</Text>}
      {items?.map((item) => (
        <Text key={item} style={styles.message}>
          • {item}
        </Text>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  notice: { borderRadius: radius.sm, borderLeftWidth: 4, padding: spacing.md, gap: spacing.xxs },
  title: typography.bodyStrong,
  message: { ...typography.body, color: colors.text },
});
