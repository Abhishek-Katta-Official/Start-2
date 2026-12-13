import { StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import type { OrnamentDividerProps } from '../../types/OrnamentDividerProps';

export function OrnamentDivider({ isOnDark = false }: OrnamentDividerProps) {
  return (
    <View style={styles.row} accessibilityElementsHidden importantForAccessibility="no-hide-descendants">
      <View style={[styles.rule, isOnDark && styles.ruleOnDark]} />
      <View style={styles.diamondSmall} />
      <View style={styles.diamond} />
      <View style={styles.diamondSmall} />
      <View style={[styles.rule, isOnDark && styles.ruleOnDark]} />
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, alignSelf: 'stretch' },
  rule: { flex: 1, height: 1, backgroundColor: colors.gold, opacity: 0.6 },
  ruleOnDark: { opacity: 0.45 },
  diamond: { width: 9, height: 9, backgroundColor: colors.gold, transform: [{ rotate: '45deg' }] },
  diamondSmall: { width: 5, height: 5, borderWidth: 1, borderColor: colors.gold, transform: [{ rotate: '45deg' }] },
});
