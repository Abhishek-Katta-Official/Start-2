import { StyleSheet, Text } from 'react-native';
import { useRealtimeStatus } from '@matrimony/api-client';
import { colors, typography } from '@matrimony/config';
import { Notice, describeError } from '@matrimony/ui';
import type { NotificationCentreNoticesProps } from '../../types/NotificationCentreNoticesProps';

export function NotificationCentreNotices({ changes }: NotificationCentreNoticesProps) {
  const isPaused = useRealtimeStatus() === 'offline';
  const error = changes.markRead.error ?? changes.markAllRead.error ?? changes.dismiss.error;
  return (
    <>
      {isPaused && <Text style={styles.paused}>Live updates paused, refreshing every minute</Text>}
      {error ? <Notice tone="danger" title="That change was not saved. Try again." message={describeError(error) ?? undefined} /> : changes.markAllRead.isSuccess && <Notice tone="success" title="All marked as read" />}
    </>
  );
}

const styles = StyleSheet.create({ paused: { ...typography.label, color: colors.mutedText } });
