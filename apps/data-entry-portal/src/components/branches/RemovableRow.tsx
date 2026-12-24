import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { PremiumButton } from '@matrimony/ui';
import type { RemovableRowProps } from '../../types/RemovableRowProps';

export function RemovableRow({ label, isReadOnly, onRemove }: RemovableRowProps) {
  return (
    <View style={styles.row}>
      <Text style={styles.label}>{label}</Text>
      {!isReadOnly && <PremiumButton label="Remove" accessibilityLabel={`Remove ${label}`} variant="ghost" onPress={onRemove} />}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.md, borderBottomWidth: 1, borderBottomColor: colors.border, paddingVertical: spacing.xs },
  label: { ...typography.body, color: colors.text, flex: 1 },
});
