import { StyleSheet, Text, View } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { StatusPill } from '../feedback/StatusPill';
import type { DataTableCellProps } from '../../types/DataTableCellProps';

export function DataTableCell({ value, isStatus, isFirst }: DataTableCellProps) {
  return (
    <View style={styles.cell}>
      {isStatus ? <StatusPill label={value} /> : <Text style={isFirst ? styles.strong : styles.text}>{value}</Text>}
    </View>
  );
}

const styles = StyleSheet.create({
  cell: { flex: 1, justifyContent: 'center' },
  strong: { ...typography.bodyStrong, color: colors.text },
  text: { ...typography.body, color: colors.text },
});
