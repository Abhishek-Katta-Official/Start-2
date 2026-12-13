import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { PremiumButton, SkinAccent } from '@matrimony/ui';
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
            <SkinAccent kind="mark" size={12} />
            <Text style={styles.pointText}>{point}</Text>
          </View>
        ))}
        <PremiumButton label={actionLabel} variant="secondary" onPress={onPress} />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flex: 1, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface, ...shadows.card },
  inner: { flex: 1, padding: spacing.lg, gap: spacing.sm },
  numeral: { ...typography.headline, color: colors.gold },
  title: { ...typography.headline, color: colors.primaryDark },
  body: { ...typography.body, color: colors.mutedText },
  point: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  pointText: { ...typography.body, color: colors.text, flexShrink: 1 },
});
