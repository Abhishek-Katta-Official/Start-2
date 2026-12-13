import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { shellPalette } from '../../constants/shellPalette';
import type { SidebarLinkProps } from '../../types/SidebarLinkProps';

export function SidebarLink({ item, isActive, isCollapsed, monogram, onPress }: SidebarLinkProps) {
  return (
    <Pressable
      accessibilityRole="link"
      accessibilityLabel={item.label}
      accessibilityState={{ selected: isActive }}
      onPress={onPress}
      style={({ pressed }) => [styles.link, isCollapsed && styles.linkCollapsed, (isActive || pressed) && styles.linkActive]}
    >
      {isCollapsed ? (
        <View style={[styles.seal, isActive && styles.sealActive]}>
          <Text style={[styles.sealText, isActive && styles.sealTextActive]}>{monogram}</Text>
        </View>
      ) : (
        <>
          <View style={[styles.marker, isActive && styles.markerActive]} />
          <Text numberOfLines={1} style={[styles.label, isActive && styles.labelActive]}>{item.label}</Text>
        </>
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  link: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingVertical: 9, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
  linkCollapsed: { justifyContent: 'center', paddingHorizontal: 0 },
  linkActive: { backgroundColor: shellPalette.activeBackground },
  marker: { width: 6, height: 6, borderRadius: 1, transform: [{ rotate: '45deg' }], borderWidth: 1, borderColor: shellPalette.divider },
  markerActive: { backgroundColor: colors.gold, borderColor: colors.gold },
  label: { ...typography.bodyStrong, color: shellPalette.linkText, opacity: shellPalette.idleOpacity, flexShrink: 1 },
  labelActive: { color: shellPalette.activeLinkText, opacity: 1 },
  seal: { width: 38, height: 38, borderRadius: 19, borderWidth: 1, borderColor: shellPalette.divider, alignItems: 'center', justifyContent: 'center' },
  sealActive: { borderColor: colors.gold, backgroundColor: colors.gold },
  sealText: { ...typography.label, color: shellPalette.linkText, opacity: shellPalette.idleOpacity },
  sealTextActive: { color: colors.primaryDark, opacity: 1 },
});
