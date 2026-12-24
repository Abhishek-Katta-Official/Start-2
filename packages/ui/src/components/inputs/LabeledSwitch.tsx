import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { LabeledSwitchProps } from '../../types/LabeledSwitchProps';
import { ToggleSwitch } from './ToggleSwitch';

export function LabeledSwitch({ caption, label, ...toggle }: LabeledSwitchProps) {
  return (
    <View style={styles.row}>
      <Text style={styles.label}>{caption ?? label}</Text>
      <ToggleSwitch label={label} {...toggle} />
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.md, minHeight: 44 },
  label: { ...typography.body, color: colors.text, flexShrink: 1 },
});
