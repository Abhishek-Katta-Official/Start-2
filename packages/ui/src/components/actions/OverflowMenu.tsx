import { Modal, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useOverflowMenu } from '../../hooks/useOverflowMenu';
import type { OverflowMenuProps } from '../../types/OverflowMenuProps';

export function OverflowMenu({ actions, label = 'More', title = 'More options' }: OverflowMenuProps) {
  const menu = useOverflowMenu();
  return actions.length === 0 ? null : (
    <View>
      <Pressable accessibilityRole="button" accessibilityLabel={label} onPress={menu.open} style={styles.trigger}>
        <Text style={styles.triggerLabel}>{label === 'More' ? '⋯  More' : label}</Text>
      </Pressable>
      <Modal visible={menu.isOpen} transparent animationType="fade" onRequestClose={menu.close}>
        <Pressable accessibilityLabel="Close menu" style={styles.backdrop} onPress={menu.close}>
          <View accessibilityRole="menu" style={styles.sheet}>
            <Text style={styles.title}>{title}</Text>
            <View style={styles.rule} />
            {actions.map((action) => (
              <Pressable
                key={action.label}
                accessibilityRole="menuitem"
                accessibilityState={{ disabled: action.isDisabled }}
                disabled={action.isDisabled}
                onPress={() => menu.run(action)}
                style={({ pressed }) => [styles.item, pressed && styles.itemPressed, action.isDisabled && styles.itemDisabled]}
              >
                <Text style={[styles.itemLabel, action.isDestructive && styles.destructive]}>{action.label}</Text>
              </Pressable>
            ))}
          </View>
        </Pressable>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  trigger: { minHeight: 44, justifyContent: 'center', paddingHorizontal: spacing.md, borderRadius: radius.pill, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface },
  triggerLabel: { ...typography.bodyStrong, color: colors.primary },
  backdrop: { flex: 1, backgroundColor: 'rgba(20, 8, 14, 0.45)', alignItems: 'center', justifyContent: 'center', padding: spacing.md },
  sheet: { width: '100%', maxWidth: 360, backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.gold, padding: spacing.md, gap: spacing.xs, ...shadows.raised },
  title: { ...typography.headline, color: colors.primaryDark, textAlign: 'center' },
  rule: { height: 1, backgroundColor: colors.gold, opacity: 0.5, marginHorizontal: spacing.xl, marginBottom: spacing.xs },
  item: { minHeight: 44, justifyContent: 'center', paddingHorizontal: spacing.md, borderRadius: radius.sm },
  itemPressed: { backgroundColor: colors.surfaceMuted },
  itemDisabled: { opacity: 0.45 },
  itemLabel: { ...typography.bodyStrong, color: colors.text },
  destructive: { color: colors.danger },
});
