import { Pressable, StyleSheet, Text, View } from 'react-native';
import { radius, spacing, typography } from '@matrimony/config';
import { shellPalette } from '../../constants/shellPalette';
import { describeUnreadBadge } from '../../helpers/describeUnreadBadge';
import type { SidebarLinkProps } from '../../types/SidebarLinkProps';

export function SidebarLink({ item, isActive, isCollapsed, monogram, onPress }: SidebarLinkProps) {
  return (
    <Pressable
      accessibilityRole="link"
      accessibilityLabel={item.unreadCount ? `${item.label}, ${item.unreadCount} unread` : item.label}
      accessibilityState={{ selected: isActive }}
      onPress={onPress}
      style={({ pressed, hovered }: { pressed: boolean; hovered?: boolean }) => [styles.link, isCollapsed && styles.linkCollapsed, (pressed || hovered) && styles.linkHover, isActive && styles.linkActive]}
    >
      {isCollapsed ? (
        <View style={[styles.seal, isActive && styles.sealActive]}>
          <Text style={[styles.sealText, isActive && styles.sealTextActive]}>{monogram}</Text>
        </View>
      ) : (
        <>
          <Text numberOfLines={1} style={[styles.label, isActive && styles.labelActive]}>{item.label}</Text>
          {!!item.unreadCount && <Text style={styles.unread}>{describeUnreadBadge(item.unreadCount)}</Text>}
        </>
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  link: { flexDirection: 'row', alignItems: 'center', paddingVertical: 9, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
  linkCollapsed: { justifyContent: 'center', paddingHorizontal: 0 },
  linkHover: { backgroundColor: shellPalette.activeBackground, opacity: 0.85 },
  linkActive: { backgroundColor: shellPalette.activeBackground, opacity: 1 },
  label: { ...typography.body, color: shellPalette.linkText, opacity: shellPalette.idleOpacity, flexShrink: 1 },
  labelActive: { ...typography.bodyStrong, color: shellPalette.activeLinkText, opacity: 1 },
  unread: { ...typography.label, marginLeft: 'auto', color: shellPalette.activeLinkText },
  seal: { width: 38, height: 38, borderRadius: 19, alignItems: 'center', justifyContent: 'center' },
  sealActive: { backgroundColor: shellPalette.activeBackground },
  sealText: { ...typography.label, color: shellPalette.linkText, opacity: shellPalette.idleOpacity },
  sealTextActive: { color: shellPalette.activeLinkText, opacity: 1 },
});