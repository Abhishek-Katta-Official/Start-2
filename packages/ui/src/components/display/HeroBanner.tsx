import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text, View } from 'react-native';
import { colors, gradients, radius, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { HeroBannerProps } from '../../types/HeroBannerProps';
import { PremiumButton } from '../actions/PremiumButton';
import { SkinAccent } from '../skin/SkinAccent';

export function HeroBanner({ overline, title, body, primaryLabel, secondaryLabel, onPrimaryPress, onSecondaryPress }: HeroBannerProps) {
  const isMobile = useDeviceClass() === 'mobile';

  return (
    <LinearGradient
      colors={gradients.hero.colors}
      start={{ x: 0, y: 0 }}
      end={{ x: 1, y: 1 }}
      style={[styles.banner, { padding: isMobile ? spacing.lg : spacing.xxl }]}
    >
      <SkinAccent kind="corner" style={styles.corner} />
      <View style={styles.overlineRow}>
        <SkinAccent kind="mark" size={14} />
        <Text style={styles.overline}>{overline}</Text>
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
  banner: { borderRadius: radius.lg, gap: spacing.md, alignItems: 'flex-start', overflow: 'hidden' },
  corner: { position: 'absolute', top: 0, right: 0 },
  overlineRow: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  overline: { ...typography.overline, color: colors.onHero, opacity: 0.72 },
  title: { ...typography.displayLarge, color: colors.onHero, maxWidth: 720 },
  titleMobile: { ...typography.displayMedium, color: colors.onHero },
  body: { ...typography.body, color: colors.onHero, opacity: 0.8, maxWidth: 640 },
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm, marginTop: spacing.xs },
});