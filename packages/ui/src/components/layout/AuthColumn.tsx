import { StyleSheet, View } from 'react-native';
import { layout, spacing } from '@matrimony/config';
import type { AuthColumnProps } from '../../types/AuthColumnProps';

export function AuthColumn({ children }: AuthColumnProps) {
  return <View style={styles.column}>{children}</View>;
}

const styles = StyleSheet.create({
  column: { width: '100%', maxWidth: layout.authColumnMaxWidth, alignSelf: 'center', gap: spacing.md },
});
