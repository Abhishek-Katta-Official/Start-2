import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { scopeColor } from '../../helpers/scopeColor';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { PermissionMatrixProps } from '../../types/PermissionMatrixProps';

export function PermissionMatrix({ title, legend, columns, rows, onCycle }: PermissionMatrixProps) {
  const isMobile = useDeviceClass() === 'mobile';
  return (
    <View style={styles.panel}>
      <View style={styles.heading}>
        <Text accessibilityRole="header" style={styles.title}>{title}</Text>
        <Text style={styles.legend}>{legend}</Text>
      </View>
      <View style={[styles.row, styles.header]}>
        <Text style={[styles.columnLabel, styles.first]}>Permission</Text>
        {columns.map((column, index) => <Text key={`${column}-${index}`} style={styles.columnLabel}>{isMobile ? column.slice(0, 6) : column}</Text>)}
      </View>
      {rows.map((row) => (
        <View key={row.key} style={[styles.row, styles.line]}>
          <Text style={[styles.label, styles.first]}>{row.label}</Text>
          {row.values.map((value, index) => (
            <Pressable key={`${columns[index]}-${index}`} accessibilityRole="button" accessibilityLabel={`${row.label} for ${columns[index]}: ${value}`} onPress={() => onCycle(row.key, index)} style={styles.cell}>
              <Text style={[styles.value, { color: scopeColor(value) }]}>{value}</Text>
            </Pressable>
          ))}
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { backgroundColor: colors.surface, borderRadius: radius.md, overflow: 'hidden', ...shadows.card },
  heading: { gap: spacing.xxs, paddingHorizontal: spacing.lg, paddingVertical: spacing.md },
  title: { ...typography.title, color: colors.primaryDark },
  legend: { ...typography.caption, color: colors.mutedText },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.lg },
  header: { backgroundColor: colors.surfaceMuted, paddingVertical: 10 },
  line: { paddingVertical: 12, borderBottomWidth: 1, borderBottomColor: colors.border },
  columnLabel: { ...typography.overline, color: colors.mutedText, flex: 1 },
  first: { flex: 2 },
  label: { ...typography.bodyStrong, color: colors.text },
  cell: { flex: 1, paddingVertical: spacing.xxs },
  value: typography.bodyStrong,
});
