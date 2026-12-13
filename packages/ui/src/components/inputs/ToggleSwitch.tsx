import { Pressable, StyleSheet, View } from 'react-native';
import { colors, radius } from '@matrimony/config';
import type { ToggleSwitchProps } from '../../types/ToggleSwitchProps';

export function ToggleSwitch({ label, value, onChange }: ToggleSwitchProps) {
  return (
    <Pressable accessibilityRole="switch" accessibilityLabel={label} accessibilityState={{ checked: value }} onPress={() => onChange(!value)} style={[styles.track, value ? styles.trackOn : styles.trackOff]}>
      <View style={styles.knob} />
    </Pressable>
  );
}

const styles = StyleSheet.create({
  track: { width: 40, height: 22, borderRadius: radius.pill, padding: 3, flexDirection: 'row' },
  trackOn: { backgroundColor: colors.primary, justifyContent: 'flex-end' },
  trackOff: { backgroundColor: colors.border, justifyContent: 'flex-start' },
  knob: { width: 16, height: 16, borderRadius: 8, backgroundColor: colors.surface },
});
