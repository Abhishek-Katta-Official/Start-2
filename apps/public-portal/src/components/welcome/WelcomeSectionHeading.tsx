import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { OrnamentDivider } from '@matrimony/ui';
import type { WelcomeSectionHeadingProps } from '../../types/WelcomeSectionHeadingProps';

export function WelcomeSectionHeading({ overline, title }: WelcomeSectionHeadingProps) {
  return (
    <View style={styles.heading}>
      <Text style={styles.overline}>{overline}</Text>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      <View style={styles.ornament}>
        <OrnamentDivider />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  heading: { alignItems: 'center', gap: spacing.xs },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.displayMedium, color: colors.primaryDark, textAlign: 'center' },
  ornament: { width: 220 },
});
