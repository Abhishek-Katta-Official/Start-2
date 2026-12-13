import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, typography } from '@matrimony/config';
import { humanize } from '../../formatting/humanize';
import { toneOfStatus } from '../../formatting/toneOfStatus';
import type { StatusPillProps } from '../../types/StatusPillProps';

const toneColors = { success: colors.success, warning: colors.warning, danger: colors.danger, info: colors.info } as const;

export function StatusPill({ label }: StatusPillProps) {
  const color = toneColors[toneOfStatus(label)];
  return (
    <View style={[styles.pill, { backgroundColor: `${color}1F` }]}>
      <Text style={[styles.label, { color }]}>{humanize(label)}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  pill: { alignSelf: 'flex-start', borderRadius: radius.pill, paddingHorizontal: 10, paddingVertical: 4 },
  label: typography.label,
});
