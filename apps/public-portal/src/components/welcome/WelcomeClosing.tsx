import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text } from 'react-native';
import { colors, gradients, radius, spacing, typography } from '@matrimony/config';
import { OrnamentDivider, PremiumButton } from '@matrimony/ui';
import type { WelcomeClosingProps } from '../../types/WelcomeClosingProps';

export function WelcomeClosing({ actionLabel, onPress }: WelcomeClosingProps) {
  return (
    <LinearGradient colors={gradients.hero.colors} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.band}>
      <OrnamentDivider isOnDark />
      <Text style={styles.quote}>“Two families, one beginning. We are honoured to help you find it.”</Text>
      <PremiumButton label={actionLabel} variant="gold" onPress={onPress} />
      <OrnamentDivider isOnDark />
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  band: { alignItems: 'center', gap: spacing.lg, padding: spacing.xl, borderRadius: radius.lg, borderWidth: 1, borderColor: colors.gold },
  quote: { ...typography.headline, color: colors.onPrimary, textAlign: 'center', fontStyle: 'italic', maxWidth: 640 },
});
