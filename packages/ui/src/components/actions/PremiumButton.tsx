import { LinearGradient } from 'expo-linear-gradient';
import { Pressable, StyleSheet, Text } from 'react-native';
import { colors, gradients, radius, spacing, typography } from '@matrimony/config';
import type { PremiumButtonProps } from '../../types/PremiumButtonProps';

const labelColors = {
  primary: colors.onPrimary,
  gold: colors.onPrimary,
  secondary: colors.primary,
  ghost: colors.primary,
} as const;

export function PremiumButton({ label, variant = 'primary', onPress, accessibilityLabel, isDisabled = false }: PremiumButtonProps) {
  const content = <Text style={[styles.label, { color: labelColors[variant] }]}>{label}</Text>;

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={accessibilityLabel ?? label}
      accessibilityState={{ disabled: isDisabled }}
      disabled={isDisabled}
      onPress={onPress}
      style={({ pressed }) => [styles.base, styles[variant], pressed && styles.pressed, isDisabled && styles.disabled]}
    >
      {variant === 'gold' ? (
        <LinearGradient colors={gradients.gold.colors} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.gradient}>
          {content}
        </LinearGradient>
      ) : (
        content
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  base: {
    borderRadius: radius.sm,
    overflow: 'hidden',
    alignSelf: 'flex-start',
    paddingVertical: 12,
    paddingHorizontal: spacing.lg,
  },
  primary: { backgroundColor: colors.primary },
  gold: { paddingVertical: 0, paddingHorizontal: 0 },
  secondary: { backgroundColor: colors.surface, borderWidth: 1.5, borderColor: colors.gold },
  ghost: { backgroundColor: 'transparent' },
  pressed: { opacity: 0.85 },
  disabled: { opacity: 0.5 },
  gradient: { paddingVertical: 12, paddingHorizontal: spacing.lg },
  label: { ...typography.bodyStrong, textAlign: 'center', letterSpacing: 0.6 },
});
