import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { Notice, PremiumButton } from '@matrimony/ui';
import { useInterestInbox } from '../../hooks/useInterestInbox';
import { mapReplyBacklogNotice } from '../../mappers/replyBacklogMapper';
import type { ReplyPendingBannerProps } from '../../types/ReplyPendingBannerProps';

export function ReplyPendingBanner({ onReplyNow }: ReplyPendingBannerProps) {
  const notice = mapReplyBacklogNotice(useInterestInbox().inbox.data?.summary);
  return notice ? (
    <View accessibilityLiveRegion="polite" style={styles.banner}>
      <Notice tone={notice.isPaused ? 'warning' : 'info'} title={notice.title} message={notice.message} />
      <PremiumButton label="Reply now" variant="secondary" onPress={onReplyNow} />
    </View>
  ) : null;
}

const styles = StyleSheet.create({
  banner: { gap: spacing.sm },
});
