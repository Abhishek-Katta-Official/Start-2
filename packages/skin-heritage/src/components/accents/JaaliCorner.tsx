import { StyleSheet, View } from 'react-native';
import type { SkinAccentProps } from '@matrimony/ui';
import { threads } from '../../constants/threads';

const cells = Array.from({ length: 25 }, (_, index) => index);

export function JaaliCorner({ size = 120, style }: SkinAccentProps) {
  return (
    <View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.grid, { width: size, height: size }, style]}>
      {cells.map((cell) => (
        <View key={cell} style={[styles.cell, { width: size / 5, height: size / 5 }]}>
          <View style={[styles.diamond, { width: size / 9, height: size / 9 }]} />
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  grid: { flexDirection: 'row', flexWrap: 'wrap', opacity: 0.14 },
  cell: { alignItems: 'center', justifyContent: 'center' },
  diamond: { borderWidth: 1, borderColor: threads.rosewood, transform: [{ rotate: '45deg' }] },
});