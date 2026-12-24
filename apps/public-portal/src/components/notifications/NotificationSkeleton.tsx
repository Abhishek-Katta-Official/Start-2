import { StyleSheet, View } from 'react-native';
import { colors, radius, spacing } from '@matrimony/config';
import type { NotificationSkeletonProps } from '../../types/NotificationSkeletonProps';

export function NotificationSkeleton({ label, rowCount }: NotificationSkeletonProps) {
  return (
    <View accessible accessibilityRole="progressbar" accessibilityLabel={label} style={styles.list}>
      {Array.from({ length: rowCount }, (_, index) => (
        <View key={index} style={styles.row} />
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  list: { gap: spacing.sm },
  row: { height: 76, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surfaceMuted },
});
