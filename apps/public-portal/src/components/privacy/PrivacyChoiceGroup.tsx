import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { SelectField } from '@matrimony/ui';
import type { PrivacyChoiceGroupProps } from '../../types/PrivacyChoiceGroupProps';

export function PrivacyChoiceGroup({ group, value, onChange }: PrivacyChoiceGroupProps) {
  return (
    <View style={styles.group} accessibilityRole="radiogroup" accessibilityLabel={group.label} accessibilityHint={group.description}>
      <SelectField label={group.label} options={group.options} selected={[value]} onChange={(next) => onChange(next[0] ?? value)} />
      <Text style={styles.description}>{group.description}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing.xs },
  description: { ...typography.label, color: colors.mutedText },
});
