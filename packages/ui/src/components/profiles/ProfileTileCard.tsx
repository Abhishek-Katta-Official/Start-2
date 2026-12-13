import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text, View } from 'react-native';
import { colors, gradients, radius, spacing, typography } from '@matrimony/config';
import type { ProfileTileCardProps } from '../../types/ProfileTileCardProps';
import { StatusBadge } from '../feedback/StatusBadge';
import { toBadgeTone } from '../../helpers/toBadgeTone';

export function ProfileTileCard({ name, initials, meta, matchLabel, badges = [], children, footer }: ProfileTileCardProps) {
  return (
    <View style={styles.card}>
      <LinearGradient colors={gradients.hero.colors} start={{ x: 0, y: 0 }} end={{ x: 0.4, y: 1 }} style={styles.portrait}>
        <Text style={styles.initials}>{initials}</Text>
        {badges.length > 0 && (
          <View style={styles.badges}>
            {badges.map((badge) => (
              <StatusBadge key={badge} label={badge} tone={toBadgeTone(badge)} />
            ))}
          </View>
        )}
      </LinearGradient>
      <View style={styles.body}>
        <Text style={styles.name} numberOfLines={1}>{name}</Text>
        <Text style={styles.meta} numberOfLines={2}>{meta}</Text>
        {matchLabel && <Text style={styles.match}>{matchLabel}</Text>}
        {children && <View style={styles.actions}>{children}</View>}
        {footer}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { backgroundColor: colors.surface, borderRadius: radius.lg, borderWidth: 1, borderColor: colors.border, overflow: 'hidden' },
  portrait: { height: 200, alignItems: 'center', justifyContent: 'center' },
  initials: { ...typography.displayLarge, color: colors.onHero, opacity: 0.9 },
  badges: { position: 'absolute', left: spacing.md, bottom: spacing.md, flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
  body: { padding: spacing.md, gap: spacing.xxs },
  name: { ...typography.headline, color: colors.text },
  meta: { ...typography.body, color: colors.mutedText },
  match: { ...typography.bodyStrong, color: colors.gold },
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs, alignItems: 'center', marginTop: spacing.sm },
});
