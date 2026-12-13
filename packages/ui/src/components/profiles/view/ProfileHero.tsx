import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text, View } from 'react-native';
import { colors, gradients, radius, shadows, spacing, typography } from '@matrimony/config';
import { pickPrimaryPhoto } from '../../../helpers/pickPrimaryPhoto';
import { pickProfileHighlights } from '../../../helpers/pickProfileHighlights';
import { useDeviceClass } from '../../../hooks/useDeviceClass';
import type { ProfileHeroProps } from '../../../types/ProfileHeroProps';
import { OrnamentDivider } from '../../display/OrnamentDivider';
import { ProfilePortrait } from './ProfilePortrait';

export function ProfileHero({ view, actions }: ProfileHeroProps) {
  const isMobile = useDeviceClass() === 'mobile';
  return (
    <LinearGradient colors={gradients.hero.colors} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={[styles.hero, isMobile && styles.heroMobile]}>
      <ProfilePortrait photo={pickPrimaryPhoto(view.photos)} initials={view.initials} size={isMobile ? 200 : 240} />
      <View style={[styles.details, isMobile && styles.detailsMobile]}>
        <Text style={styles.overline}>{`Profile ${view.profileNumber}`}</Text>
        <Text accessibilityRole="header" style={isMobile ? styles.nameMobile : styles.name}>{view.displayName}</Text>
        {view.age !== null && <Text style={styles.age}>{`${view.age} years`}</Text>}
        {view.headline && <Text style={styles.headline}>{`“${view.headline}”`}</Text>}
        <OrnamentDivider isOnDark />
        <View style={styles.facts}>
          {pickProfileHighlights(view).map((fact) => (
            <View key={fact.code} style={styles.fact}>
              <Text style={styles.factLabel}>{fact.label}</Text>
              <Text style={styles.factValue}>{fact.value}</Text>
            </View>
          ))}
        </View>
        {actions && <View style={styles.actions}>{actions}</View>}
      </View>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  hero: { flexDirection: 'row', gap: spacing.xl, padding: spacing.xl, borderRadius: radius.lg, overflow: 'hidden', alignItems: 'center', ...shadows.raised },
  heroMobile: { flexDirection: 'column', padding: spacing.lg, gap: spacing.lg },
  details: { flex: 1, gap: spacing.sm, minWidth: 0 },
  detailsMobile: { alignSelf: 'stretch', alignItems: 'center' },
  overline: { ...typography.overline, color: colors.onHero, opacity: 0.72 },
  name: { ...typography.displayLarge, color: colors.onHero },
  nameMobile: { ...typography.displayMedium, color: colors.onHero, textAlign: 'center' },
  age: { ...typography.title, color: colors.onHero, opacity: 0.85 },
  headline: { ...typography.body, color: colors.onHero, opacity: 0.8 },
  facts: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
  fact: { borderWidth: 1, borderColor: 'rgba(255, 255, 255, 0.24)', borderRadius: radius.sm, paddingVertical: spacing.xs, paddingHorizontal: spacing.sm, gap: spacing.xxs },
  factLabel: { ...typography.overline, color: colors.onHero, opacity: 0.7 },
  factValue: { ...typography.bodyStrong, color: colors.onHero },
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm, marginTop: spacing.sm },
});
