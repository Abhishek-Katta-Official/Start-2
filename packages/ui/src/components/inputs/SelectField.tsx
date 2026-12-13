import { Modal, Pressable, StyleSheet, Text, TextInput, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useSelectField } from '../../hooks/useSelectField';
import type { SelectFieldProps } from '../../types/SelectFieldProps';
import { FieldLabel } from './FieldLabel';
import { SelectOptionList } from './select/SelectOptionList';

const searchableFrom = 8;

export function SelectField(props: SelectFieldProps) {
  const { label, options, selected, allowsMultiple = false, isRequired, isEdited, placeholder } = props;
  const select = useSelectField(props);
  return (
    <View style={styles.group}>
      <FieldLabel label={label} isRequired={isRequired} isEdited={isEdited} />
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={label}
        accessibilityHint={select.summary ?? 'Nothing selected'}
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
          <Pressable accessibilityRole="none" style={styles.sheet} onPress={() => undefined}>
            <Text style={styles.sheetTitle}>{label}</Text>
            <View style={styles.rule} />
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
              <Pressable accessibilityRole="button" onPress={select.close} style={[styles.footerButton, styles.done]}>
                <Text style={styles.doneLabel}>Done</Text>
              </Pressable>
            </View>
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
  chevron: { ...typography.bodyStrong, color: colors.gold },
  backdrop: { flex: 1, backgroundColor: 'rgba(20, 8, 14, 0.45)', alignItems: 'center', justifyContent: 'center', padding: spacing.md },
  sheet: {
    width: '100%',
    maxWidth: 440,
    backgroundColor: colors.surface,
    borderRadius: radius.md,
    borderWidth: 1,
    borderColor: colors.gold,
    padding: spacing.md,
    gap: spacing.sm,
    ...shadows.raised,
  },
  sheetTitle: { ...typography.headline, color: colors.primaryDark, textAlign: 'center' },
  rule: { height: 1, backgroundColor: colors.gold, opacity: 0.5, marginHorizontal: spacing.xl },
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
  footerButton: { paddingVertical: 10, paddingHorizontal: spacing.lg, borderRadius: radius.pill },
  clear: { ...typography.bodyStrong, color: colors.primary },
  done: { backgroundColor: colors.primary },
  doneLabel: { ...typography.bodyStrong, color: colors.onPrimary },
});
