import { Pressable, ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { toChipLabel } from '../../../formatting/toChipLabel';
import type { SelectOptionListProps } from '../../../types/SelectOptionListProps';

export function SelectOptionList({ label, options, selected, allowsMultiple, onChoose }: SelectOptionListProps) {
  return (
    <ScrollView style={styles.list} accessibilityRole={allowsMultiple ? 'list' : 'radiogroup'} accessibilityLabel={label}>
      {options.map((option) => (
        <Pressable
          key={option}
          accessibilityRole={allowsMultiple ? 'checkbox' : 'radio'}
          accessibilityState={{ checked: selected.includes(option) }}
          aria-checked={selected.includes(option)}
          onPress={() => onChoose(option)}
          style={({ pressed }) => [styles.option, (pressed || selected.includes(option)) && styles.optionActive]}
        >
          <View style={[allowsMultiple ? styles.box : styles.circle, selected.includes(option) && styles.markSelected]}>
            {selected.includes(option) && <Text style={styles.tick}>{allowsMultiple ? '✓' : '•'}</Text>}
          </View>
          <Text style={[styles.optionLabel, selected.includes(option) && styles.optionLabelSelected]}>{toChipLabel(option)}</Text>
        </Pressable>
      ))}
      {options.length === 0 && <Text style={styles.empty}>No options match your search.</Text>}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  list: { maxHeight: 360 },
  option: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingVertical: 10, paddingHorizontal: spacing.md, borderRadius: radius.sm },
  optionActive: { backgroundColor: colors.primaryLight },
  box: { width: 18, height: 18, borderRadius: 3, borderWidth: 1.5, borderColor: colors.gold, alignItems: 'center', justifyContent: 'center' },
  circle: { width: 18, height: 18, borderRadius: 9, borderWidth: 1.5, borderColor: colors.gold, alignItems: 'center', justifyContent: 'center' },
  markSelected: { backgroundColor: colors.primary, borderColor: colors.primary },
  tick: { ...typography.caption, color: colors.onPrimary, lineHeight: 14 },
  optionLabel: { ...typography.body, color: colors.text, flexShrink: 1 },
  optionLabelSelected: { ...typography.bodyStrong, color: colors.primary },
  empty: { ...typography.body, color: colors.mutedText, padding: spacing.md },
});
