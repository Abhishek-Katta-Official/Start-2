import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { PopupFrameProps } from '../types/PopupFrameProps';

export function PlainPopupFrame({ phase, messages, onRetry, style, children }: PopupFrameProps) {
  const isBusy = phase === 'loading' || phase === 'slow';
  return (
    <View style={style}>
      {children}
      {(isBusy || phase === 'failed') && (
        <View accessibilityRole="progressbar" accessibilityLiveRegion="polite" style={styles.overlay}>
          <Text style={styles.status}>{phase === 'failed' ? 'Could not load this.' : phase === 'slow' ? 'Still working…' : messages[0]}</Text>
          {phase === 'failed' && onRetry && (
            <Pressable accessibilityRole="button" onPress={onRetry}>
              <Text style={styles.retry}>Retry</Text>
            </Pressable>
          )}
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  overlay: { position: 'absolute', top: 0, right: 0, bottom: 0, left: 0, alignItems: 'center', justifyContent: 'center', gap: spacing.sm, backgroundColor: colors.surface },
  status: { ...typography.body, color: colors.mutedText },
  retry: { ...typography.bodyStrong, color: colors.primary },
});