import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { WelcomeStepProps } from '../../types/WelcomeStepProps';

export function WelcomeStep({ numeral, title, body }: WelcomeStepProps) {
  return (
    <View style={styles.step}>
      <View style={styles.seal}>
        <Text style={styles.numeral}>{numeral}</Text>
      </View>
      <Text style={styles.title}>{title}</Text>
      <Text style={styles.body}>{body}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  step: { flex: 1, alignItems: 'center', gap: spacing.sm, padding: spacing.md },
  seal: { width: 64, height: 64, borderRadius: 32, borderWidth: 1.5, borderColor: colors.gold, backgroundColor: colors.primaryDark, alignItems: 'center', justifyContent: 'center' },
  numeral: { ...typography.title, color: colors.gold },
  title: { ...typography.title, color: colors.primaryDark, textAlign: 'center' },
  body: { ...typography.body, color: colors.mutedText, textAlign: 'center' },
});
