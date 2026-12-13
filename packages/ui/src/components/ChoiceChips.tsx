import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { toChipLabel } from '../formatting/toChipLabel';
import { FieldLabel } from './FieldLabel';
import type { ChoiceChipsProps } from '../types/ChoiceChipsProps';

export function ChoiceChips({ label, options, selected, onChange, allowsMultiple = false, isRequired, isEdited }: ChoiceChipsProps) {
  const toggle = (option: string) => {
    const isSelected = selected.includes(option);
    if (allowsMultiple) {
      onChange(isSelected ? selected.filter((value) => value !== option) : [...selected, option]);
    } else {
      onChange(isSelected ? [] : [option]);
    }
  };

  return (
    <View style={styles.group}>
      <FieldLabel label={label} isRequired={isRequired} isEdited={isEdited} />
      <View style={styles.chips}>
        {options.map((option) => {
          const isSelected = selected.includes(option);
          return (
            <Pressable
              key={option}
              accessibilityRole={allowsMultiple ? 'checkbox' : 'radio'}
              accessibilityState={{ checked: isSelected }}
              aria-checked={isSelected}
              onPress={() => toggle(option)}
              style={[styles.chip, isSelected && styles.chipSelected]}
            >
              <Text style={[styles.chipLabel, isSelected && styles.chipLabelSelected]}>{toChipLabel(option)}</Text>
            </Pressable>
          );
        })}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
  chip: {
    borderRadius: radius.pill,
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.surface,
    paddingHorizontal: 14,
    paddingVertical: 8,
  },
  chipSelected: { backgroundColor: colors.primary, borderColor: colors.primary },
  chipLabel: { ...typography.label, color: colors.text },
  chipLabelSelected: { color: colors.onPrimary },
});
