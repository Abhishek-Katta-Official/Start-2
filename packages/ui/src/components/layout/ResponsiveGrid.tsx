import { Children } from 'react';
import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { ResponsiveGridProps } from '../../types/ResponsiveGridProps';

const columnCounts = { mobile: 1, tablet: 2, laptop: 3 } as const;

export function ResponsiveGrid({ children }: ResponsiveGridProps) {
  const columnCount = columnCounts[useDeviceClass()];
  const basis = `${Math.floor(100 / columnCount) - 2}%` as `${number}%`;

  return (
    <View style={styles.grid}>
      {Children.toArray(children).map((child, index) => (
        <View key={index} style={{ flexBasis: basis, flexGrow: 1 }}>
          {child}
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
});
