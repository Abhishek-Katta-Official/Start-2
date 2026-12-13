import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { mapPhotoRequestRow } from '../../mappers/photoRequestMapper';
import type { PhotoRequestRowProps } from '../../types/PhotoRequestRowProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { StatusBadge } from '../feedback/StatusBadge';

export function PhotoRequestRow({ request, isConfirming, onDecide }: PhotoRequestRowProps) {
  const row = mapPhotoRequestRow(request, isConfirming);
  return (
    <View style={styles.row}>
      <View style={styles.header}>
        <Text style={styles.title}>{row.title}</Text>
        <StatusBadge label={row.badgeLabel} tone={row.badgeTone} />
      </View>
      <Text style={styles.subtitle}>{row.subtitle}</Text>
      {row.confirmation && <Notice tone="warning" title="Revoke photo access?" message={row.confirmation} />}
      {row.actions.length > 0 && <ActionRow actions={row.actions.map((action) => ({ label: action.label, variant: action.variant, onPress: () => onDecide(request, action.decision) }))} />}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { gap: spacing.xs, padding: spacing.md, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface },
  header: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', gap: spacing.sm, flexWrap: 'wrap' },
  title: { ...typography.bodyStrong, color: colors.text },
  subtitle: { ...typography.caption, color: colors.mutedText },
});
