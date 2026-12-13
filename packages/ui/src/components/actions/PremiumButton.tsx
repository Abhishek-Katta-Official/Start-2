import { LinearGradient } from 'expo-linear-gradient';
import { Animated, Pressable, StyleSheet, Text } from 'react-native';
import { colors, gradients, radius, spacing, typography } from '@matrimony/config';
import { useButtonHighlight } from '../../hooks/useButtonHighlight';
import { useHighlightLabelColor } from '../../hooks/useHighlightLabelColor';
import { usePressScale } from '../../hooks/usePressScale';
import type { PremiumButtonProps } from '../../types/PremiumButtonProps';
import { SkinButtonBackdrop } from '../skin/SkinButtonBackdrop';

const labelColors = {
  primary: colors.onPrimary,
  gold: colors.onPrimary,
  secondary: colors.primary,
  ghost: colors.primary,
} as const;

export function PremiumButton({ label, variant = 'primary', onPress, accessibilityLabel, isDisabled = false }: PremiumButtonProps) {
  const highlight = useButtonHighlight();
  const isHighlighted = highlight.isHighlighted && !isDisabled;
  const labelColor = useHighlightLabelColor(isHighlighted, labelColors[variant]);
  const pressStyle = usePressScale(highlight.isPressed && !isDisabled);
  return (
    <Animated.View style={[styles.holder, pressStyle]}>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={accessibilityLabel ?? label}
        accessibilityState={{ disabled: isDisabled }}
        disabled={isDisabled}
        onPress={onPress}
        {...highlight.handlers}
        style={[styles.base, styles[variant], isDisabled && styles.disabled]}
      >
        {variant === 'gold' && <LinearGradient colors={gradients.gold.colors} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={StyleSheet.absoluteFill} />}
        {!isDisabled && <SkinButtonBackdrop variant={variant} isHighlighted={isHighlighted} />}
        <Text style={[styles.label, { color: labelColor }]}>{label}</Text>
      </Pressable>
    </Animated.View>
  );
}

const styles = StyleSheet.create({
  holder: { alignSelf: 'flex-start' },
  base: {
    borderRadius: radius.pill,
    overflow: 'hidden',
    minHeight: 44,
    justifyContent: 'center',
    paddingVertical: 12,
    paddingHorizontal: spacing.lg,
  },
  primary: { backgroundColor: colors.primary },
  gold: { backgroundColor: colors.gold },
  secondary: { backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.border },
  ghost: { backgroundColor: 'transparent' },
  disabled: { opacity: 0.5 },
  label: { ...typography.bodyStrong, textAlign: 'center' },
});