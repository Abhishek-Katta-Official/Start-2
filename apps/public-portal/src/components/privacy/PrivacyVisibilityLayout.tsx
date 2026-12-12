import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { useDeviceClass } from '@matrimony/ui';
import type { PrivacyVisibilityLayoutProps } from '../../types/PrivacyVisibilityLayoutProps';

export function PrivacyVisibilityLayout({ children, explanation }: PrivacyVisibilityLayoutProps) {
  const isLaptop = useDeviceClass() === 'laptop';
  return (
    <View style={isLaptop ? styles.row : styles.column}>
      <View style={isLaptop ? styles.settings : styles.column}>{children}</View>
      <View style={isLaptop ? styles.explanation : styles.column}>{explanation}</View>
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing.lg },
  column: { gap: spacing.md },
  settings: { flex: 2, gap: spacing.md },
  explanation: { flex: 1, gap: spacing.md },
});
