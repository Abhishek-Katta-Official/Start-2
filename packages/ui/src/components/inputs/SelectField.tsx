import { Modal, Pressable, StyleSheet, Text, TextInput, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useSelectField } from '../../hooks/useSelectField';
import { useButtonHighlight } from '../../hooks/useButtonHighlight';
import { useHighlightLabelColor } from '../../hooks/useHighlightLabelColor';
import type { SelectFieldProps } from '../../types/SelectFieldProps';
import { PopupSurface } from '../feedback/PopupSurface';
import { SkinAccent } from '../skin/SkinAccent';
import { SkinButtonBackdrop } from '../skin/SkinButtonBackdrop';
import { FieldLabel } from './FieldLabel';
import { SelectOptionList } from './select/SelectOptionList';

const searchableFrom = 8;

export function SelectField(props: SelectFieldProps) {
  const { label, options, selected, allowsMultiple = false, isRequired, isEdited, isLabelHidden, placeholder } = props;
  const select = useSelectField(props);
  const done = useButtonHighlight();
  const doneColor = useHighlightLabelColor(done.isHighlighted, colors.onPrimary);
  return (
    <View style={styles.group}>
      {!isLabelHidden && <FieldLabel label={label} isRequired={isRequired} isEdited={isEdited} />}
      <Pressable
        accessibilityRole="combobox"
        accessibilityLabel={label}
        accessibilityHint={select.summary ?? 'Nothing selected'}
        aria-expanded={select.isOpen}
        onPress={select.open}
        style={[styles.trigger, isEdited && styles.edited]}
      >
        <Text numberOfLines={1} style={[styles.value, !select.summary && styles.placeholder]}>
          {select.summary ?? placeholder ?? (allowsMultiple ? 'Select one or more' : 'Select an option')}
        </Text>
        <Text style={styles.chevron}>▾</Text>
      </Pressable>
      <Modal visible={select.isOpen} transparent animationType="fade" onRequestClose={select.close}>
        <Pressable accessibilityLabel="Close options" style={styles.backdrop} onPress={select.close}>
          <Pressable accessibilityRole="none" style={styles.sheetHolder} onPress={() => undefined}>
            <PopupSurface style={styles.sheet}>
            <Text style={styles.sheetTitle}>{label}</Text>
            <SkinAccent kind="rule" />
            {options.length >= searchableFrom && (
              <TextInput
                accessibilityLabel={`Search ${label}`}
                value={select.query}
                onChangeText={select.setQuery}
                placeholder="Search"
                placeholderTextColor={colors.mutedText}
                style={styles.search}
              />
            )}
            <SelectOptionList label={label} options={select.visibleOptions} selected={selected} allowsMultiple={allowsMultiple} onChoose={select.choose} />
            <View style={styles.footer}>
              {selected.length > 0 && !isRequired && (
                <Pressable accessibilityRole="button" onPress={select.clear} style={styles.footerButton}>
                  <Text style={styles.clear}>Clear</Text>
                </Pressable>
              )}
              <Pressable accessibilityRole="button" onPress={select.close} {...done.handlers} style={[styles.footerButton, styles.done]}>
                <SkinButtonBackdrop variant="primary" isHighlighted={done.isHighlighted} />
                <Text style={[styles.doneLabel, { color: doneColor }]}>Done</Text>
              </Pressable>
            </View>
            </PopupSurface>
          </Pressable>
        </Pressable>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing.xs, flexGrow: 1, minWidth: 220 },
  trigger: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: spacing.sm,
    backgroundColor: colors.surface,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radius.sm,
    paddingHorizontal: spacing.md,
    paddingVertical: 12,
  },
  edited: { borderColor: colors.gold, borderWidth: 1.5 },
  value: { ...typography.body, color: colors.text, flex: 1 },
  placeholder: { color: colors.mutedText },
  chevron: { ...typography.bodyStrong, color: colors.mutedText },
  backdrop: { flex: 1, backgroundColor: 'rgba(9, 9, 11, 0.45)', alignItems: 'center', justifyContent: 'center', padding: spacing.md },
  sheetHolder: { width: '100%', maxWidth: 440 },
  sheet: {
    backgroundColor: colors.surface,
    borderRadius: radius.md,
    borderWidth: 1,
    borderColor: colors.border,
    padding: spacing.md,
    gap: spacing.sm,
    ...shadows.raised,
  },
  sheetTitle: { ...typography.headline, color: colors.primaryDark },
  search: {
    ...typography.body,
    color: colors.text,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radius.sm,
    paddingHorizontal: spacing.md,
    paddingVertical: 10,
    backgroundColor: colors.background,
  },
  footer: { flexDirection: 'row', justifyContent: 'flex-end', gap: spacing.sm },
  footerButton: { paddingVertical: 10, paddingHorizontal: spacing.lg, borderRadius: radius.pill, overflow: 'hidden' },
  clear: { ...typography.bodyStrong, color: colors.primary },
  done: { backgroundColor: colors.primary },
  doneLabel: { ...typography.bodyStrong },
});
