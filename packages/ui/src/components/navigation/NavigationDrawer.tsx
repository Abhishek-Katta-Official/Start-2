import { Pressable, StyleSheet, View } from 'react-native';
import type { NavigationDrawerProps } from '../../types/NavigationDrawerProps';
import { SkinTransition } from '../skin/SkinTransition';
import { SidebarNavigation } from './SidebarNavigation';

export function NavigationDrawer({ title, items, activePath, topInset, onClose, onNavigate }: NavigationDrawerProps) {
  return (
    <View style={styles.overlay}>
      <SkinTransition transitionKey="drawer" variant="drawer">
      <SidebarNavigation
        title={title}
        items={items}
        activePath={activePath}
        isCollapsed={false}
        topInset={topInset}
        toggleLabel="Close menu"
        onToggle={onClose}
        onNavigate={(path) => (onClose(), onNavigate(path))}
      />
      </SkinTransition>
      <Pressable accessibilityRole="button" accessibilityLabel="Close menu" onPress={onClose} style={styles.backdrop} />
    </View>
  );
}

const styles = StyleSheet.create({
  overlay: { position: 'absolute', top: 0, right: 0, bottom: 0, left: 0, flexDirection: 'row', zIndex: 20 },
  backdrop: { flex: 1, backgroundColor: 'rgba(9, 9, 11, 0.45)' },
});
