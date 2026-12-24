import { LinearGradient } from 'expo-linear-gradient';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, portalTheme, radius, spacing, typography } from '@matrimony/config';
import { shellPalette } from '../../constants/shellPalette';
import type { CompactHeaderProps } from '../../types/CompactHeaderProps';

export function CompactHeader({ title, topInset, onMenuPress, accessory }: CompactHeaderProps) {
  return (
    <LinearGradient colors={shellPalette.background} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={[styles.header, { paddingTop: topInset + spacing.sm }]}>
      <Pressable accessibilityRole="button" accessibilityLabel="Open menu" onPress={onMenuPress} style={styles.menu}>
        <View style={styles.bar} />
        <View style={styles.bar} />
        <View style={styles.bar} />
      </Pressable>
      <View style={styles.brandText}>
        <Text numberOfLines={1} style={styles.brand}>{portalTheme.label}</Text>
        <Text numberOfLines={1} style={styles.portal}>{title}</Text>
      </View>
      {accessory}
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  header: { flexDirection: 'row', alignItems: 'center', gap: spacing.md, paddingHorizontal: spacing.md, paddingBottom: spacing.sm, borderBottomWidth: 1, borderBottomColor: shellPalette.divider },
  menu: { width: 40, height: 40, borderRadius: radius.sm, borderWidth: 1, borderColor: colors.gold, alignItems: 'center', justifyContent: 'center', gap: 4 },
  bar: { width: 18, height: 2, borderRadius: 1, backgroundColor: colors.gold },
  brandText: { flex: 1, gap: spacing.xxs },
  brand: { ...typography.title, color: shellPalette.brandText },
  portal: { ...typography.overline, color: colors.gold },
});
