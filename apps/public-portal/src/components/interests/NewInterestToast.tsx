import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { Notice, PremiumButton } from '@matrimony/ui';
import type { NewInterestToastProps } from '../../types/NewInterestToastProps';

export function NewInterestToast({ isVisible, onView }: NewInterestToastProps) {
  return (
    <View accessibilityLiveRegion="polite" style={styles.toast}>
      {isVisible && <Notice tone="info" title="New interest" />}
      {isVisible && <PremiumButton label="View" variant="secondary" onPress={onView} />}
    </View>
  );
}

const styles = StyleSheet.create({
  toast: { gap: spacing.sm },
});
