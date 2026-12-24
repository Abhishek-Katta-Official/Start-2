import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { describeVerifiedDates } from '../../mappers/verifiedDetailMapper';
import type { VerifiedDetailsSectionProps } from '../../types/VerifiedDetailsSectionProps';
import { StatusBadge } from '../feedback/StatusBadge';

export function VerifiedDetailsSection({ details }: VerifiedDetailsSectionProps) {
  return (
    <View style={styles.card}>
      <Text accessibilityRole="header" style={styles.title}>What was checked</Text>
      {details.length === 0 && <Text style={styles.note}>No detail on this profile has been compared with a document.</Text>}
      {details.map((detail) => (
        <View key={detail.typeCode} style={styles.detail}>
          <StatusBadge label={detail.label} tone="verified" />
          <Text style={styles.scope}>{detail.scopeStatement}</Text>
          <Text style={styles.note}>{describeVerifiedDates(detail)}</Text>
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, padding: spacing.lg, gap: spacing.md, ...shadows.card },
  title: { ...typography.headline, color: colors.primaryDark },
  detail: { gap: spacing.xs },
  scope: { ...typography.body, color: colors.text },
  note: { ...typography.caption, color: colors.mutedText },
});
