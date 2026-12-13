import { Pressable, ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { StepIndicatorProps } from '../../types/StepIndicatorProps';

export function StepIndicator({ steps, currentIndex, completedSteps = [], onSelect }: StepIndicatorProps) {
  return (
    <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={styles.row}>
      {steps.map((step, index) => {
        const isCurrent = index === currentIndex;
        const isDone = completedSteps.includes(index);
        return (
          <Pressable
            key={step}
            accessibilityRole="tab"
            accessibilityState={{ selected: isCurrent }}
            onPress={() => onSelect?.(index)}
            style={[styles.step, isCurrent && styles.stepCurrent]}
          >
            <View style={[styles.number, isDone && styles.numberDone, isCurrent && styles.numberCurrent]}>
              <Text style={[styles.numberLabel, (isDone || isCurrent) && styles.numberLabelActive]}>{isDone ? '✓' : index + 1}</Text>
            </View>
            <Text style={[styles.stepLabel, isCurrent && styles.stepLabelCurrent]}>{step}</Text>
          </Pressable>
        );
      })}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  row: { gap: spacing.xs, paddingVertical: spacing.xs },
  step: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: spacing.xs,
    paddingHorizontal: spacing.sm,
    paddingVertical: 6,
    borderRadius: radius.pill,
  },
  stepCurrent: { backgroundColor: colors.primaryLight },
  number: {
    width: 24,
    height: 24,
    borderRadius: 12,
    alignItems: 'center',
    justifyContent: 'center',
    borderWidth: 1,
    borderColor: colors.border,
    backgroundColor: colors.surface,
  },
  numberDone: { backgroundColor: colors.success, borderColor: colors.success },
  numberCurrent: { backgroundColor: colors.primary, borderColor: colors.primary },
  numberLabel: { ...typography.caption, color: colors.mutedText },
  numberLabelActive: { color: colors.onPrimary },
  stepLabel: { ...typography.label, color: colors.mutedText },
  stepLabelCurrent: { color: colors.primary },
});
