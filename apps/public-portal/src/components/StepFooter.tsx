import { ActivityIndicator, StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import { Notice, PremiumButton } from '@matrimony/ui';
import type { StepFooterProps } from '../types/StepFooterProps';

export function StepFooter({ isSaving, error, onSave, label = 'Save and continue' }: StepFooterProps) {
  return (
    <View style={styles.footer}>
      {error && <Notice tone="danger" title={error} />}
      {isSaving ? <ActivityIndicator color={colors.primary} /> : <PremiumButton label={label} onPress={onSave} />}
    </View>
  );
}

const styles = StyleSheet.create({
  footer: { gap: spacing.sm },
});
