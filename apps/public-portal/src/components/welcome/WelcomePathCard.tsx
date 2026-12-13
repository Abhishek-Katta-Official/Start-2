import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { PremiumButton } from '@matrimony/ui';
import type { WelcomePathCardProps } from '../../types/WelcomePathCardProps';

export function WelcomePathCard({ numeral, title, body, points, actionLabel, onPress }: WelcomePathCardProps) {
  return (
    <View style={styles.card}>
      <View style={styles.inner}>
        <Text style={styles.numeral}>{numeral}</Text>
        <Text accessibilityRole="header" style={styles.title}>{title}</Text>
        <Text style={styles.body}>{body}</Text>
        {points.map((point) => (
          <View key={point} style={styles.point}>
            <View style={styles.diamond} />
            <Text style={styles.pointText}>{point}</Text>
          </View>
        ))}
        <PremiumButton label={actionLabel} variant="secondary" onPress={onPress} />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flex: 1, padding: 6, borderRadius: radius.md, borderWidth: 1, borderColor: colors.gold, backgroundColor: colors.surface, ...shadows.card },
  inner: { flex: 1, padding: spacing.lg, gap: spacing.sm, borderRadius: radius.sm, borderWidth: 1, borderColor: colors.border },
  numeral: { ...typography.headline, color: colors.gold },
  title: { ...typography.headline, color: colors.primaryDark },
  body: { ...typography.body, color: colors.mutedText, fontStyle: 'italic' },
  point: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  diamond: { width: 7, height: 7, backgroundColor: colors.gold, transform: [{ rotate: '45deg' }] },
  pointText: { ...typography.body, color: colors.text, flexShrink: 1 },
});
