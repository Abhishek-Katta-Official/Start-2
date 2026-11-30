import { Pressable, StyleSheet, Text, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { colors, layout, spacing } from '@matrimony/config';
import { useDeviceClass } from '../hooks/useDeviceClass';
import type { NavigationItem } from '../types/NavigationItem';
import type { NavigationShellProps } from '../types/NavigationShellProps';

export function NavigationShell({ title, items, activePath, onNavigate, children }: NavigationShellProps) {
  const deviceClass = useDeviceClass();
  const insets = useSafeAreaInsets();
  const isActive = (item: NavigationItem) => item.path === activePath;

  if (deviceClass === 'laptop') {
    return (
      <View style={styles.row}>
        <View style={[styles.sidebar, { paddingTop: insets.top + spacing.lg }]}>
          <Text style={styles.brand}>{title}</Text>
          {items.map((item) => (
            <Pressable
              key={item.path}
              accessibilityRole="link"
              onPress={() => onNavigate(item.path)}
              style={[styles.sidebarItem, isActive(item) && styles.sidebarItemActive]}
            >
              <Text style={styles.sidebarLabel}>{item.label}</Text>
            </Pressable>
          ))}
        </View>
        <View style={styles.content}>{children}</View>
      </View>
    );
  }

  return (
    <View style={styles.column}>
      <View style={[styles.header, { paddingTop: insets.top + spacing.sm }]}>
        <Text style={styles.brand}>{title}</Text>
        {deviceClass === 'tablet' && (
          <View style={styles.headerLinks}>
            {items.map((item) => (
              <Pressable key={item.path} accessibilityRole="link" onPress={() => onNavigate(item.path)}>
                <Text style={[styles.headerLink, isActive(item) && styles.headerLinkActive]}>{item.label}</Text>
              </Pressable>
            ))}
          </View>
        )}
      </View>
      <View style={styles.content}>{children}</View>
      {deviceClass === 'mobile' && (
        <View style={[styles.bottomBar, { paddingBottom: insets.bottom }]}>
          {items.map((item) => (
            <Pressable
              key={item.path}
              accessibilityRole="tab"
              onPress={() => onNavigate(item.path)}
              style={styles.bottomBarItem}
            >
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
  sidebar: { width: layout.sidebarWidth, backgroundColor: colors.navy, paddingHorizontal: spacing.md, gap: spacing.xs },
  sidebarItem: { paddingVertical: spacing.sm, paddingHorizontal: spacing.md, borderRadius: layout.cornerRadius },
  sidebarItemActive: { backgroundColor: colors.blue },
  sidebarLabel: { color: colors.onPrimary, fontSize: 15, fontWeight: '600' },
  brand: { color: colors.onPrimary, fontSize: 18, fontWeight: '700', marginBottom: spacing.sm },
  header: {
    backgroundColor: colors.navy,
    paddingHorizontal: spacing.md,
    paddingBottom: spacing.sm,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    flexWrap: 'wrap',
    gap: spacing.sm,
  },
  headerLinks: { flexDirection: 'row', gap: spacing.md, flexWrap: 'wrap' },
  headerLink: { color: colors.onPrimary, opacity: 0.8, fontSize: 15, fontWeight: '600' },
  headerLinkActive: { opacity: 1, textDecorationLine: 'underline' },
  content: { flex: 1 },
  bottomBar: {
    flexDirection: 'row',
    backgroundColor: colors.surface,
    borderTopWidth: StyleSheet.hairlineWidth,
    borderTopColor: colors.border,
    minHeight: layout.bottomBarHeight,
  },
  bottomBarItem: { flex: 1, alignItems: 'center', justifyContent: 'center', paddingHorizontal: spacing.xs },
  bottomBarLabel: { color: colors.mutedText, fontSize: 12, fontWeight: '600' },
  bottomBarLabelActive: { color: colors.blue },
});
