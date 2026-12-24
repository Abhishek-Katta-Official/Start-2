import { StyleSheet, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { colors, spacing } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import { useNavigationState } from '../../hooks/useNavigationState';
import { useSidebarState } from '../../hooks/useSidebarState';
import type { NavigationShellProps } from '../../types/NavigationShellProps';
import { SkinTransition } from '../skin/SkinTransition';
import { MobileTabBar } from './MobileTabBar';
import { CompactHeader } from './CompactHeader';
import { NavigationDrawer } from './NavigationDrawer';
import { SidebarNavigation } from './SidebarNavigation';

export function NavigationShell({ title, items, pathname, onNavigate, headerAccessory, children }: NavigationShellProps) {
  const deviceClass = useDeviceClass();
  const insets = useSafeAreaInsets();
  const navigation = useNavigationState(items, pathname);
  const sidebar = useSidebarState();
  return deviceClass === 'laptop' ? (
    <View style={styles.row}>
      <SidebarNavigation
        title={title}
        items={navigation.items}
        activePath={navigation.activePath}
        isCollapsed={sidebar.isCollapsed}
        topInset={insets.top}
        toggleLabel={sidebar.isCollapsed ? 'Open sidebar' : 'Close sidebar'}
        onToggle={sidebar.toggleCollapsed}
        onNavigate={onNavigate}
      />
      <View style={styles.content}>
        {headerAccessory && <View style={[styles.accessory, { paddingTop: insets.top + spacing.sm }]}>{headerAccessory}</View>}
        <SkinTransition transitionKey={pathname} style={styles.content}>{children}</SkinTransition>
      </View>
    </View>
  ) : (
    <View style={styles.column}>
      <CompactHeader title={title} topInset={insets.top} onMenuPress={sidebar.openDrawer} accessory={headerAccessory} />
      <SkinTransition transitionKey={pathname} style={styles.content}>{children}</SkinTransition>
      {deviceClass === 'mobile' && <MobileTabBar items={navigation.items} activePath={navigation.activePath} bottomInset={insets.bottom} onNavigate={onNavigate} />}
      {sidebar.isDrawerOpen && (
        <NavigationDrawer title={title} items={navigation.items} activePath={navigation.activePath} topInset={insets.top} onClose={sidebar.closeDrawer} onNavigate={onNavigate} />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flex: 1, flexDirection: 'row', backgroundColor: colors.background },
  column: { flex: 1, backgroundColor: colors.background },
  content: { flex: 1 },
  accessory: { flexDirection: 'row', justifyContent: 'flex-end', paddingHorizontal: spacing.xl, paddingBottom: spacing.xs },
});