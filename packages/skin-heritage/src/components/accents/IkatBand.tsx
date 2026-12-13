import { StyleSheet, View } from 'react-native';
import type { SkinAccentProps } from '@matrimony/ui';
import { threads } from '../../constants/threads';

const diamonds = Array.from({ length: 240 }, (_, index) => (index % 4 === 3 ? threads.marigold : index % 2 === 0 ? threads.rosewood : threads.indigo));

export function IkatBand({ style }: SkinAccentProps) {
  return (
    <View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.band, style]}>
      {diamonds.map((color, index) => (
        <View key={index} style={[styles.diamond, { backgroundColor: color }]} />
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  band: { flexDirection: 'row', alignItems: 'center', alignSelf: 'stretch', height: 8, overflow: 'hidden', gap: 6, paddingHorizontal: 3 },
  diamond: { width: 5, height: 5, transform: [{ rotate: '45deg' }] },
});