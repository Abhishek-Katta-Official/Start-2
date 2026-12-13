import { StyleSheet, View } from 'react-native';
import type { SkinAccentProps } from '@matrimony/ui';
import { threads } from '../../constants/threads';

export function KanthaRule({ style }: SkinAccentProps) {
  return (
    <View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.rule, style]}>
      <View style={[styles.stitch, styles.rosewood]} />
      <View style={[styles.stitch, styles.marigold]} />
    </View>
  );
}

const styles = StyleSheet.create({
  rule: { alignSelf: 'stretch', gap: 2 },
  stitch: { borderTopWidth: 1.5, borderStyle: 'dashed' },
  rosewood: { borderColor: threads.rosewood },
  marigold: { borderColor: threads.marigold, marginLeft: 4 },
});