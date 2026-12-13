import { StyleSheet, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { colors } from '@matrimony/config';
import { useDeviceClass } from '../hooks/useDeviceClass';
import { useNavigationState } from '../hooks/useNavigationState';
import { useSidebarState } from '../hooks/useSidebarState';
import type { NavigationShellProps } from '../types/NavigationShellProps';
import { MobileTabBar } from './MobileTabBar';
import { CompactHeader } from './navigation/CompactHeader';
import { NavigationDrawer } from './navigation/NavigationDrawer';
import { SidebarNavigation } from './navigation/SidebarNavigation';

export function NavigationShell({ title, items, pathname, onNavigate, children }: NavigationShellProps) {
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
      <View style={styles.content}>{children}</View>
    </View>
  ) : (
    <View style={styles.column}>
      <CompactHeader title={title} topInset={insets.top} onMenuPress={sidebar.openDrawer} />
      <View style={styles.content}>{children}</View>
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
});
