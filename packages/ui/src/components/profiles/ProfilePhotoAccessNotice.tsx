import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { useRequestPhoto } from '../../hooks/useRequestPhoto';
import { mapPhotoAccess } from '../../mappers/photoAccessMapper';
import type { ProfilePhotoAccessNoticeProps } from '../../types/ProfilePhotoAccessNoticeProps';
import { ChangeError } from '../members/ChangeError';
import { Notice } from '../feedback/Notice';
import { PremiumButton } from '../actions/PremiumButton';

export function ProfilePhotoAccessNotice({ view }: ProfilePhotoAccessNoticeProps) {
  const display = mapPhotoAccess(view);
  const photo = useRequestPhoto(view);
  return display ? (
    <View style={styles.block} accessibilityLiveRegion="polite">
      <Notice tone={display.tone} title={display.title} message={display.message} />
      {display.actionLabel && !photo.isBusy && <PremiumButton label={display.actionLabel} variant="gold" onPress={photo.request} />}
      <ChangeError error={photo.error} />
    </View>
  ) : null;
}

const styles = StyleSheet.create({
  block: { gap: spacing.sm },
});
