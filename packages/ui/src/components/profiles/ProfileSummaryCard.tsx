import { LinearGradient } from 'expo-linear-gradient';
import { StyleSheet, Text, View } from 'react-native';
import { colors, gradients, radius, shadows, spacing, typography } from '@matrimony/config';
import type { ProfileSummaryCardProps } from '../../types/ProfileSummaryCardProps';
import { StatusBadge } from '../feedback/StatusBadge';

const badgeTones = { Verified: 'verified', Premium: 'premium', 'Recommended by your matchmaker': 'premium', Published: 'verified', Submitted: 'pending', Draft: 'pending', Rejected: 'rejected', Connected: 'verified', 'Awaiting reply': 'pending', Declined: 'rejected', Withdrawn: 'pending', Expired: 'rejected', 'Sent by matchmaker': 'premium' } as const;

export function ProfileSummaryCard({ name, initials, meta, matchLabel, badges = [], children }: ProfileSummaryCardProps) {
  return (
    <View style={styles.card}>
      <LinearGradient colors={gradients.hero.colors} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.avatar}>
        <Text style={styles.initials}>{initials}</Text>
      </LinearGradient>
      <View style={styles.details}>
        <Text style={styles.name}>{name}</Text>
        <Text style={styles.meta}>{meta}</Text>
        {matchLabel && <Text style={styles.match}>{matchLabel}</Text>}
        {badges.length > 0 && (
          <View style={styles.badges}>
            {badges.map((badge) => (
              <StatusBadge key={badge} label={badge} tone={badgeTones[badge as keyof typeof badgeTones] ?? 'pending'} />
            ))}
          </View>
        )}
      </View>
      {children && <View style={styles.actions}>{children}</View>}
    </View>
  );
}

const styles = StyleSheet.create({
  card: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    gap: spacing.md,
    backgroundColor: colors.surface,
    borderRadius: radius.lg,
    padding: spacing.lg,
    ...shadows.card,
  },
  avatar: { width: 64, height: 64, borderRadius: 32, alignItems: 'center', justifyContent: 'center' },
  initials: { ...typography.headline, color: colors.onPrimary },
  details: { flex: 1, minWidth: 180, gap: spacing.xxs },
  name: { ...typography.headline, color: colors.text },
  meta: { ...typography.body, color: colors.mutedText },
  match: { ...typography.bodyStrong, color: colors.gold },
  badges: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs, marginTop: spacing.xxs },
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs, alignItems: 'center' },
});
