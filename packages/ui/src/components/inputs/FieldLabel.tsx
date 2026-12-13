import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { FieldLabelProps } from '../../types/FieldLabelProps';

export function FieldLabel({ label, isRequired, isEdited }: FieldLabelProps) {
  return (
    <View style={styles.row}>
      <Text style={styles.label}>{isRequired ? `${label} *` : label}</Text>
      {isEdited && (
        <View style={styles.tag}>
          <Text style={styles.tagLabel}>Edited</Text>
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  label: { ...typography.label, color: colors.mutedText },
  tag: { backgroundColor: colors.goldLight, borderRadius: radius.pill, paddingHorizontal: 6, paddingVertical: 1 },
  tagLabel: { ...typography.caption, color: colors.gold },
});
