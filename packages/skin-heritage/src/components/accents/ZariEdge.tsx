import { StyleSheet, View } from 'react-native';
import type { SkinAccentProps } from '@matrimony/ui';
import { threads } from '../../constants/threads';

const scallops = Array.from({ length: 160 }, (_, index) => index);

export function ZariEdge({ style }: SkinAccentProps) {
  return (
    <View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.edge, style]}>
      {scallops.map((scallop) => (
        <View key={scallop} style={styles.scallop} />
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  edge: { flexDirection: 'row', alignSelf: 'stretch', height: 7, overflow: 'hidden' },
  scallop: { width: 12, height: 6, borderBottomLeftRadius: 6, borderBottomRightRadius: 6, backgroundColor: threads.marigold, marginRight: 1 },
});