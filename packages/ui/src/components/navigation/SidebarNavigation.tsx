import { LinearGradient } from 'expo-linear-gradient';
import { Pressable, ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, layout, portalTheme, radius, spacing, typography } from '@matrimony/config';
import { shellPalette } from '../../constants/shellPalette';
import { assignMonograms } from '../../helpers/assignMonograms';
import { groupNavigationItems } from '../../helpers/groupNavigationItems';
import { toMonogram } from '../../helpers/toMonogram';
import type { SidebarNavigationProps } from '../../types/SidebarNavigationProps';
import { SidebarLink } from './SidebarLink';

export function SidebarNavigation({ title, items, activePath, isCollapsed, topInset, toggleLabel, onToggle, onNavigate }: SidebarNavigationProps) {
  const monograms = assignMonograms(items);
  return (
    <LinearGradient
      colors={shellPalette.background}
      start={{ x: 0, y: 0 }}
      end={{ x: 1, y: 1 }}
      style={[styles.sidebar, { width: isCollapsed ? layout.sidebarCollapsedWidth : layout.sidebarWidth, paddingTop: topInset + spacing.lg }]}
    >
      <View style={[styles.brandRow, isCollapsed && styles.centered]}>
        <View style={styles.crest}>
          <Text style={styles.crestText}>{toMonogram(portalTheme.label)}</Text>
        </View>
        {!isCollapsed && (
          <View style={styles.brandText}>
            <Text numberOfLines={1} style={styles.brand}>{portalTheme.label}</Text>
            <Text numberOfLines={1} style={styles.portal}>{title}</Text>
          </View>
        )}
      </View>
      <Pressable accessibilityRole="button" accessibilityLabel={toggleLabel} onPress={onToggle} style={[styles.toggle, isCollapsed && styles.centered]}>
        <Text style={styles.toggleText}>{isCollapsed ? '»' : `«  ${toggleLabel}`}</Text>
      </Pressable>
      <View style={styles.ornament}>
        <View style={styles.rule} />
        <View style={styles.diamond} />
        <View style={styles.rule} />
      </View>
      <ScrollView style={styles.scroll} contentContainerStyle={styles.groups} showsVerticalScrollIndicator={false}>
        {groupNavigationItems(items).map((group, index) => (
          <View key={`${group.name}-${index}`} style={styles.group}>
            {group.name && !isCollapsed ? <Text style={styles.groupLabel}>{group.name}</Text> : index > 0 && <View style={styles.groupDivider} />}
            {group.items.map((item) => (
              <SidebarLink key={item.path} item={item} isActive={item.path === activePath} isCollapsed={isCollapsed} monogram={monograms.get(item.path) ?? ''} onPress={() => onNavigate(item.path)} />
            ))}
          </View>
        ))}
      </ScrollView>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  sidebar: { height: '100%', paddingHorizontal: spacing.sm, paddingBottom: spacing.md, gap: spacing.sm, borderRightWidth: 1, borderRightColor: shellPalette.divider },
  brandRow: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.xs },
  centered: { justifyContent: 'center', alignItems: 'center', paddingHorizontal: 0 },
  crest: { width: 44, height: 44, borderRadius: 22, borderWidth: 1.5, borderColor: colors.gold, alignItems: 'center', justifyContent: 'center' },
  crestText: { ...typography.title, color: colors.gold },
  brandText: { flex: 1, gap: spacing.xxs },
  brand: { ...typography.title, color: shellPalette.brandText },
  portal: { ...typography.overline, color: colors.gold },
  toggle: { alignSelf: 'stretch', paddingVertical: spacing.xs, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
  toggleText: { ...typography.label, color: shellPalette.linkText, opacity: shellPalette.idleOpacity },
  ornament: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs, paddingHorizontal: spacing.xs },
  rule: { flex: 1, height: 1, backgroundColor: shellPalette.divider },
  diamond: { width: 7, height: 7, backgroundColor: colors.gold, transform: [{ rotate: '45deg' }] },
  scroll: { flex: 1 },
  groups: { gap: spacing.sm, paddingBottom: spacing.lg },
  group: { gap: spacing.xxs },
  groupLabel: { ...typography.overline, color: colors.gold, paddingHorizontal: spacing.sm, paddingTop: spacing.xs },
  groupDivider: { height: 1, marginVertical: spacing.xs, marginHorizontal: spacing.sm, backgroundColor: shellPalette.divider },
});
