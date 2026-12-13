import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, typography } from '@matrimony/config';
import type { StatusBadgeProps } from '../../types/StatusBadgeProps';

const tones = {
  verified: { background: colors.success, text: colors.onPrimary },
  premium: { background: colors.goldLight, text: colors.gold },
  pending: { background: colors.goldLight, text: colors.warning },
  rejected: { background: colors.primaryLight, text: colors.danger },
} as const;

export function StatusBadge({ label, tone }: StatusBadgeProps) {
  return (
    <View style={[styles.badge, { backgroundColor: tones[tone].background }]}>
      <Text style={[styles.label, { color: tones[tone].text }]}>{label}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  badge: { alignSelf: 'flex-start', borderRadius: radius.pill, paddingHorizontal: 10, paddingVertical: 4 },
  label: typography.label,
});
