import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import type { FieldRowProps } from '../types/FieldRowProps';

export function FieldRow({ children }: FieldRowProps) {
  return <View style={styles.row}>{children}</View>;
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
});
