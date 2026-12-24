import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { NotificationChannelSwitchProps } from '../../types/NotificationChannelSwitchProps';
import { StatusBadge } from '../feedback/StatusBadge';
import { ToggleSwitch } from '../inputs/ToggleSwitch';

export function NotificationChannelSwitch({ choice, onToggle }: NotificationChannelSwitchProps) {
  return (
    <View style={styles.row}>
      <Text style={styles.label}>{choice.label}</Text>
      {choice.isLocked ? (
        <View accessible accessibilityRole="switch" accessibilityLabel={`${choice.accessibilityLabel}, always on for your safety`} accessibilityState={{ checked: true, disabled: true }}>
          <StatusBadge label="Always on" tone="verified" />
        </View>
      ) : (
        <ToggleSwitch label={choice.accessibilityLabel} value={choice.isOn} onChange={(isOn) => onToggle(choice.key, isOn)} />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.md, minHeight: 44 },
  label: { ...typography.body, color: colors.text, flexShrink: 1 },
});
