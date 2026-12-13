import { ActivityIndicator, StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { usePhotoRequestInbox } from '../../hooks/usePhotoRequestInbox';
import type { PhotoRequestInboxProps } from '../../types/PhotoRequestInboxProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { ChangeError } from '../members/ChangeError';
import { Notice } from '../feedback/Notice';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { PhotoRequestRow } from './PhotoRequestRow';

const tabs = { Received: 'Incoming', Sent: 'Outgoing' } as const;

export function PhotoRequestInbox({ api, cacheKey }: PhotoRequestInboxProps) {
  const inbox = usePhotoRequestInbox(api, cacheKey);
  const items = inbox.requests.data ?? [];
  return (
    <FormCard title="Photo requests" subtitle="Members who asked to see photos you share on request, and the requests you sent.">
      <SegmentedTabs tabs={Object.keys(tabs)} active={inbox.direction === 'Incoming' ? 'Received' : 'Sent'} onChange={(tab) => inbox.setDirection(tabs[tab as keyof typeof tabs])} />
      <ChangeError error={inbox.error} />
      {inbox.requests.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : inbox.requests.isError ? (
        <View style={styles.list}>
          <Notice tone="danger" title="Photo requests could not load" message={describeError(inbox.requests.error) ?? undefined} />
          <ActionRow actions={[{ label: 'Retry', onPress: () => void inbox.requests.refetch() }]} />
        </View>
      ) : items.length === 0 ? (
        <Notice tone="info" title="No photo requests" message={inbox.direction === 'Incoming' ? 'Requests to see your On request photos appear here.' : 'Requests you send from a profile appear here.'} />
      ) : (
        <View style={styles.list}>{items.map((request) => <PhotoRequestRow key={request.id} request={request} isConfirming={inbox.confirmingId === request.id} onDecide={inbox.decide} />)}</View>
      )}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  list: { gap: spacing.sm },
});
