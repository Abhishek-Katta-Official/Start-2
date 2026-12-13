import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { PremiumButton } from '@matrimony/ui';
import { loaderCopy } from '../constants/loaderCopy';
import { useCyclingMessage } from '../hooks/useCyclingMessage';
import type { LoaderStatusProps } from '../types/LoaderStatusProps';
import { FadeRiseTransition } from './FadeRiseTransition';

export function LoaderStatus({ phase, messages, isReducedMotion, onRetry }: LoaderStatusProps) {
  const message = useCyclingMessage(messages, phase, isReducedMotion);
  return phase === 'failed' ? (
    <View style={styles.failure}>
      <Text style={styles.message}>{loaderCopy.failed}</Text>
      {onRetry && <PremiumButton label={loaderCopy.retry} variant="secondary" onPress={onRetry} />}
    </View>
  ) : (
    <FadeRiseTransition transitionKey={message} variant="tab" isReducedMotion={isReducedMotion}>
      <Text style={styles.message}>{message}</Text>
    </FadeRiseTransition>
  );
}

const styles = StyleSheet.create({
  failure: { alignItems: 'center', gap: spacing.sm },
  message: { ...typography.body, color: colors.mutedText, textAlign: 'center' },
});