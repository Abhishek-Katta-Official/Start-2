import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { pickVisibleColumns } from '../../helpers/pickVisibleColumns';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import { DataTableCell } from './DataTableCell';
import type { DataTableProps } from '../../types/DataTableProps';

export function DataTable({ title, columns, rows, emptyMessage = 'Nothing to show yet.', hasStatusColumn = true }: DataTableProps) {
  const visible = pickVisibleColumns(columns.length, useDeviceClass() === 'mobile');
  const statusIndex = hasStatusColumn ? columns.length - 1 : -1;
  return (
    <View style={styles.panel}>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      <View style={[styles.row, styles.header]}>
        {visible.map((index) => <Text key={columns[index]} style={styles.columnLabel}>{columns[index]}</Text>)}
      </View>
      {rows.length === 0 && <Text style={styles.empty}>{emptyMessage}</Text>}
      {rows.map((row) => (
        <Pressable key={row.key} disabled={!row.onPress} onPress={row.onPress} style={({ pressed }) => [styles.row, styles.line, pressed && styles.pressed]}>
          {visible.map((index) => <DataTableCell key={index} value={row.cells[index] ?? ''} isStatus={index === statusIndex} isFirst={index === 0} />)}
        </Pressable>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { backgroundColor: colors.surface, borderRadius: radius.md, overflow: 'hidden', ...shadows.card },
  title: { ...typography.title, color: colors.primaryDark, paddingHorizontal: spacing.lg, paddingVertical: spacing.md },
  row: { flexDirection: 'row', gap: spacing.md, paddingHorizontal: spacing.lg },
  header: { backgroundColor: colors.surfaceMuted, paddingVertical: 10 },
  columnLabel: { ...typography.overline, color: colors.mutedText, flex: 1 },
  line: { paddingVertical: 14, borderBottomWidth: 1, borderBottomColor: colors.border },
  pressed: { backgroundColor: colors.primaryLight },
  empty: { ...typography.body, color: colors.mutedText, padding: spacing.lg },
});
