import { Modal, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useButtonHighlight } from '../../hooks/useButtonHighlight';
import { useHighlightLabelColor } from '../../hooks/useHighlightLabelColor';
import { useOverflowMenu } from '../../hooks/useOverflowMenu';
import type { OverflowMenuProps } from '../../types/OverflowMenuProps';
import { PopupSurface } from '../feedback/PopupSurface';
import { SkinAccent } from '../skin/SkinAccent';
import { SkinButtonBackdrop } from '../skin/SkinButtonBackdrop';

export function OverflowMenu({ actions, label = 'More', title }: OverflowMenuProps) {
  const menu = useOverflowMenu();
  const highlight = useButtonHighlight();
  const labelColor = useHighlightLabelColor(highlight.isHighlighted, colors.primary);
  return actions.length === 0 ? null : (
    <View>
      <Pressable accessibilityRole="button" accessibilityLabel={title ? `${label}: ${title}` : label} onPress={menu.open} {...highlight.handlers} style={styles.trigger}>
        <SkinButtonBackdrop variant="secondary" isHighlighted={highlight.isHighlighted} />
        <Text style={[styles.triggerLabel, { color: labelColor }]}>{label === 'More' ? '⋯  More' : label}</Text>
      </Pressable>
      <Modal visible={menu.isOpen} transparent animationType="fade" onRequestClose={menu.close}>
        <Pressable accessibilityLabel="Close menu" style={styles.backdrop} onPress={menu.close}>
          <PopupSurface style={styles.sheet}>
            <View accessibilityRole="menu" style={styles.list}>
              <Text style={styles.title}>{title ?? 'More options'}</Text>
              <SkinAccent kind="rule" />
              {actions.map((action) => (
                <Pressable
                  key={action.label}
                  accessibilityRole="menuitem"
                  aria-disabled={action.isDisabled}
                  disabled={action.isDisabled}
                  onPress={() => menu.run(action)}
                  style={({ pressed }) => [styles.item, pressed && styles.itemPressed, action.isDisabled && styles.itemDisabled]}
                >
                  <Text style={[styles.itemLabel, action.isDestructive && styles.destructive]}>{action.label}</Text>
                </Pressable>
              ))}
            </View>
          </PopupSurface>
        </Pressable>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  trigger: { minHeight: 44, justifyContent: 'center', paddingHorizontal: spacing.md, borderRadius: radius.pill, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface, overflow: 'hidden' },
  triggerLabel: { ...typography.bodyStrong },
  backdrop: { flex: 1, backgroundColor: 'rgba(9, 9, 11, 0.45)', alignItems: 'center', justifyContent: 'center', padding: spacing.md },
  sheet: { width: '100%', maxWidth: 360, backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, ...shadows.raised },
  list: { padding: spacing.md, gap: spacing.xs },
  title: { ...typography.headline, color: colors.primaryDark },
  item: { minHeight: 44, justifyContent: 'center', paddingHorizontal: spacing.md, borderRadius: radius.sm },
  itemPressed: { backgroundColor: colors.surfaceMuted },
  itemDisabled: { opacity: 0.45 },
  itemLabel: { ...typography.bodyStrong, color: colors.text },
  destructive: { color: colors.danger },
});