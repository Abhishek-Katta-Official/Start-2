import { LinearGradient } from 'expo-linear-gradient';
import { Pressable, ScrollView, StyleSheet, Text, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { colors, gradients, layout, portalTheme, radius, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../hooks/useDeviceClass';
import { MobileTabBar } from './MobileTabBar';
import type { NavigationItem } from '../types/NavigationItem';
import type { NavigationShellProps } from '../types/NavigationShellProps';

const isLightShell = portalTheme.navigation === 'light';
const shellColors = isLightShell ? ([colors.surface, colors.surface] as const) : gradients.hero.colors;
const shellText = isLightShell ? colors.primaryDark : colors.onPrimary;
const linkText = isLightShell ? colors.mutedText : colors.onPrimary;
const activeLinkText = isLightShell ? colors.primary : colors.goldLight;
const idleOpacity = isLightShell ? 1 : 0.78;

export function NavigationShell({ title, items, activePath, onNavigate, children }: NavigationShellProps) {
  const deviceClass = useDeviceClass();
  const insets = useSafeAreaInsets();
  const isActive = (item: NavigationItem) => item.path === activePath;

  if (deviceClass === 'laptop') {
    return (
      <View style={styles.row}>
        <LinearGradient
          colors={shellColors}
          start={{ x: 0, y: 0 }}
          end={{ x: 1, y: 1 }}
          style={[styles.sidebar, { paddingTop: insets.top + spacing.xl }]}
        >
          <Text style={styles.brand}>{portalTheme.label}</Text>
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
        colors={shellColors}
        start={{ x: 0, y: 0 }}
        end={{ x: 1, y: 1 }}
        style={[styles.header, { paddingTop: insets.top + spacing.md }]}
      >
        <View>
          <Text style={styles.headerBrand}>{portalTheme.label}</Text>
          <Text style={styles.portal}>{title}</Text>
        </View>
        {deviceClass === 'tablet' && (
          <ScrollView horizontal showsHorizontalScrollIndicator={false} style={styles.headerScroll} contentContainerStyle={styles.headerLinks}>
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
          </ScrollView>
        )}
      </LinearGradient>
      <View style={styles.content}>{children}</View>
      {deviceClass === 'mobile' && <MobileTabBar items={items} activePath={activePath} bottomInset={insets.bottom} onNavigate={onNavigate} />}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flex: 1, flexDirection: 'row', backgroundColor: colors.background },
  column: { flex: 1, backgroundColor: colors.background },
  sidebar: {
    width: layout.sidebarWidth,
    paddingHorizontal: spacing.md,
    gap: spacing.xs,
    borderRightWidth: isLightShell ? 1 : 0,
    borderRightColor: colors.border,
  },
  brand: { ...typography.headline, color: shellText },
  headerBrand: { ...typography.title, color: shellText },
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
  sidebarItemActive: { backgroundColor: isLightShell ? colors.primaryLight : 'rgba(255, 255, 255, 0.08)' },
  marker: { width: 3, height: 18, borderRadius: 2 },
  markerActive: { backgroundColor: colors.gold },
  sidebarLabel: { ...typography.bodyStrong, color: linkText, opacity: idleOpacity },
  sidebarLabelActive: { color: activeLinkText, opacity: 1 },
  header: {
    paddingHorizontal: spacing.lg,
    paddingBottom: spacing.md,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    flexWrap: 'wrap',
    gap: spacing.sm,
    borderBottomWidth: isLightShell ? 1 : 0,
    borderBottomColor: colors.border,
  },
  headerScroll: { flexGrow: 0, flexShrink: 1, maxWidth: '100%' },
  headerLinks: { flexDirection: 'row', gap: spacing.lg, alignItems: 'center' },
  headerLink: { ...typography.bodyStrong, color: linkText, opacity: idleOpacity },
  headerLinkActive: { color: activeLinkText, opacity: 1, textDecorationLine: 'underline' },
  content: { flex: 1 },
});
