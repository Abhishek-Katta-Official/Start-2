import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { useMatchmakerService } from '../../hooks/useMatchmakerService';
import type { MatchmakerServicePanelProps } from '../../types/MatchmakerServicePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { MatchmakerServiceContent } from './MatchmakerServiceContent';

export function MatchmakerServicePanel(props: MatchmakerServicePanelProps) {
  const service = useMatchmakerService(props.api, props.cacheKey);
  return service.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : service.isError ? (
    <>
      <Notice tone="danger" title="Your matchmaker details could not load" message={describeError(service.error) ?? undefined} />
      <ActionRow actions={[{ label: 'Retry', onPress: () => void service.refetch() }]} />
    </>
  ) : (
    <MatchmakerServiceContent {...props} service={service.data} />
  );
}
