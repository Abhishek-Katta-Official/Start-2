import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text, View } from 'react-native';
import { colors, gradients, radius, shadows, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { HeroBannerProps } from '../../types/HeroBannerProps';
import { OrnamentDivider } from './OrnamentDivider';
import { PremiumButton } from '../actions/PremiumButton';

export function HeroBanner({ overline, title, body, primaryLabel, secondaryLabel, onPrimaryPress, onSecondaryPress }: HeroBannerProps) {
  const isMobile = useDeviceClass() === 'mobile';

  return (
    <LinearGradient
      colors={gradients.hero.colors}
      start={{ x: 0, y: 0 }}
      end={{ x: 1, y: 1 }}
      style={[styles.banner, { padding: isMobile ? spacing.lg : spacing.xxl }]}
    >
      <Text style={styles.overline}>{overline}</Text>
      <View style={styles.ornament}>
        <OrnamentDivider isOnDark />
      </View>
      <Text accessibilityRole="header" style={isMobile ? styles.titleMobile : styles.title}>
        {title}
      </Text>
      <Text style={styles.body}>{body}</Text>
      <View style={styles.actions}>
        <PremiumButton label={primaryLabel} variant="gold" onPress={onPrimaryPress} />
        {secondaryLabel && <PremiumButton label={secondaryLabel} variant="secondary" onPress={onSecondaryPress} />}
      </View>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  banner: { borderRadius: radius.lg, gap: spacing.md, alignItems: 'center', borderWidth: 1, borderColor: colors.gold, ...shadows.raised },
  ornament: { width: 240 },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.displayLarge, color: colors.onPrimary, maxWidth: 720, textAlign: 'center' },
  titleMobile: { ...typography.displayMedium, color: colors.onPrimary, textAlign: 'center' },
  body: { ...typography.body, color: colors.goldLight, maxWidth: 640, textAlign: 'center' },
  actions: { flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'center', gap: spacing.sm, marginTop: spacing.xs },
});
