import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, layout, radius, shadows, spacing, typography } from '@matrimony/config';
import { useMobileTabs } from '../../hooks/useMobileTabs';
import type { MobileTabBarProps } from '../../types/MobileTabBarProps';
import { SkinAccent } from '../skin/SkinAccent';

export function MobileTabBar({ items, activePath, bottomInset, onNavigate }: MobileTabBarProps) {
  const view = useMobileTabs(items, activePath, onNavigate);
  return (
    <View>
      {view.isMoreOpen && (
        <View style={styles.sheet}>
          {view.overflow.map((item) => (
            <Pressable key={item.path} accessibilityRole="link" onPress={() => view.press(item.path)} style={styles.sheetItem}>
              <Text style={[styles.sheetLabel, item.path === activePath && styles.labelActive]}>{item.label}</Text>
            </Pressable>
          ))}
        </View>
      )}
      <SkinAccent kind="band" />
      <View style={[styles.bar, { paddingBottom: bottomInset }]}>
        {view.tabs.map((item) => (
          <Pressable key={item.path} accessibilityRole="tab" accessibilityState={{ selected: item.isActive }} onPress={() => view.press(item.path)} style={styles.item}>
            <View style={[styles.dot, item.isActive && styles.dotActive]} />
            <Text numberOfLines={1} style={[styles.label, item.isActive && styles.labelActive]}>{item.label}</Text>
          </Pressable>
        ))}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  bar: { flexDirection: 'row', backgroundColor: colors.surface, minHeight: layout.bottomBarHeight, ...shadows.raised },
  item: { flex: 1, alignItems: 'center', justifyContent: 'center', gap: spacing.xxs, paddingHorizontal: spacing.xs },
  dot: { width: 6, height: 6, borderRadius: 3 },
  dotActive: { backgroundColor: colors.gold },
  label: { ...typography.caption, color: colors.mutedText },
  labelActive: { color: colors.primary, fontFamily: typography.label.fontFamily },
  sheet: { backgroundColor: colors.surface, borderTopLeftRadius: radius.md, borderTopRightRadius: radius.md, paddingVertical: spacing.sm, ...shadows.raised },
  sheetItem: { paddingVertical: spacing.sm, paddingHorizontal: spacing.lg },
  sheetLabel: { ...typography.bodyStrong, color: colors.text },
});
