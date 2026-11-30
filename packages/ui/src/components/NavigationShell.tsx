import { LinearGradient } from 'expo-linear-gradient';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { colors, gradients, layout, radius, shadows, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../hooks/useDeviceClass';
import type { NavigationItem } from '../types/NavigationItem';
import type { NavigationShellProps } from '../types/NavigationShellProps';

const brandName = 'Matrimony';

export function NavigationShell({ title, items, activePath, onNavigate, children }: NavigationShellProps) {
  const deviceClass = useDeviceClass();
  const insets = useSafeAreaInsets();
  const isActive = (item: NavigationItem) => item.path === activePath;

  if (deviceClass === 'laptop') {
    return (
      <View style={styles.row}>
        <LinearGradient
          colors={gradients.hero.colors}
          start={{ x: 0, y: 0 }}
          end={{ x: 1, y: 1 }}
          style={[styles.sidebar, { paddingTop: insets.top + spacing.xl }]}
        >
          <Text style={styles.brand}>{brandName}</Text>
          <Text style={styles.portal}>{title}</Text>
          <View style={styles.sidebarItems}>
            {items.map((item) => (
              <Pressable
                key={item.path}
                accessibilityRole="link"
                accessibilityState={{ selected: isActive(item) }}
                onPress={() => onNavigate(item.path)}
                style={[styles.sidebarItem, isActive(item) && styles.sidebarItemActive]}
              >
                <View style={[styles.marker, isActive(item) && styles.markerActive]} />
                <Text style={[styles.sidebarLabel, isActive(item) && styles.sidebarLabelActive]}>{item.label}</Text>
              </Pressable>
            ))}
          </View>
        </LinearGradient>
        <View style={styles.content}>{children}</View>
      </View>
    );
  }

  return (
    <View style={styles.column}>
      <LinearGradient
        colors={gradients.hero.colors}
        start={{ x: 0, y: 0 }}
        end={{ x: 1, y: 1 }}
        style={[styles.header, { paddingTop: insets.top + spacing.md }]}
      >
        <View>
          <Text style={styles.headerBrand}>{brandName}</Text>
          <Text style={styles.portal}>{title}</Text>
        </View>
        {deviceClass === 'tablet' && (
          <View style={styles.headerLinks}>
            {items.map((item) => (
              <Pressable
                key={item.path}
                accessibilityRole="link"
                accessibilityState={{ selected: isActive(item) }}
                onPress={() => onNavigate(item.path)}
              >
                <Text style={[styles.headerLink, isActive(item) && styles.headerLinkActive]}>{item.label}</Text>
              </Pressable>
            ))}
          </View>
        )}
      </LinearGradient>
      <View style={styles.content}>{children}</View>
      {deviceClass === 'mobile' && (
        <View style={[styles.bottomBar, { paddingBottom: insets.bottom }]}>
          {items.map((item) => (
            <Pressable
              key={item.path}
              accessibilityRole="tab"
              accessibilityState={{ selected: isActive(item) }}
              onPress={() => onNavigate(item.path)}
              style={styles.bottomBarItem}
            >
              <View style={[styles.dot, isActive(item) && styles.dotActive]} />
              <Text numberOfLines={1} style={[styles.bottomBarLabel, isActive(item) && styles.bottomBarLabelActive]}>
                {item.label}
              </Text>
            </Pressable>
          ))}
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flex: 1, flexDirection: 'row', backgroundColor: colors.background },
  column: { flex: 1, backgroundColor: colors.background },
  sidebar: { width: layout.sidebarWidth, paddingHorizontal: spacing.md, gap: spacing.xs },
  brand: { ...typography.headline, color: colors.onPrimary },
  headerBrand: { ...typography.title, color: colors.onPrimary },
  portal: { ...typography.overline, color: colors.gold },
  sidebarItems: { marginTop: spacing.lg, gap: spacing.xs },
  sidebarItem: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: spacing.sm,
    paddingVertical: 10,
    paddingHorizontal: spacing.md,
    borderRadius: radius.sm,
  },
  sidebarItemActive: { backgroundColor: 'rgba(255, 255, 255, 0.08)' },
  marker: { width: 3, height: 18, borderRadius: 2 },
  markerActive: { backgroundColor: colors.gold },
  sidebarLabel: { ...typography.bodyStrong, color: colors.onPrimary, opacity: 0.78 },
  sidebarLabelActive: { color: colors.goldLight, opacity: 1 },
  header: {
    paddingHorizontal: spacing.lg,
    paddingBottom: spacing.md,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    flexWrap: 'wrap',
    gap: spacing.sm,
  },
  headerLinks: { flexDirection: 'row', gap: spacing.lg, flexWrap: 'wrap' },
  headerLink: { ...typography.bodyStrong, color: colors.onPrimary, opacity: 0.78 },
  headerLinkActive: { color: colors.goldLight, opacity: 1, textDecorationLine: 'underline' },
  content: { flex: 1 },
  bottomBar: {
    flexDirection: 'row',
    backgroundColor: colors.surface,
    minHeight: layout.bottomBarHeight,
    ...shadows.raised,
  },
  bottomBarItem: { flex: 1, alignItems: 'center', justifyContent: 'center', gap: spacing.xxs, paddingHorizontal: spacing.xs },
  dot: { width: 6, height: 6, borderRadius: 3 },
  dotActive: { backgroundColor: colors.gold },
  bottomBarLabel: { ...typography.caption, color: colors.mutedText },
  bottomBarLabelActive: { color: colors.primary, fontFamily: typography.label.fontFamily },
});
