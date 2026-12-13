import { StyleSheet, View } from 'react-native';
import type { SkinAccentProps } from '@matrimony/ui';
import { threads } from '../../constants/threads';

export function ButtaMark({ size = 16, style }: SkinAccentProps) {
  return (
    <View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[{ width: size, height: size }, styles.centre, style]}>
      <View style={[styles.drop, { width: size * 0.72, height: size * 0.72, borderRadius: size * 0.36 }]}>
        <View style={[styles.eye, { width: size * 0.22, height: size * 0.22, borderRadius: size * 0.11 }]} />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  centre: { alignItems: 'center', justifyContent: 'center' },
  drop: { backgroundColor: threads.rosewood, borderTopRightRadius: 0, transform: [{ rotate: '-45deg' }], alignItems: 'center', justifyContent: 'center' },
  eye: { backgroundColor: threads.ivory },
});