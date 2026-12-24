import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { useVerificationCentre } from '../../hooks/useVerificationCentre';
import { mapVerificationChecks } from '../../mappers/verificationCheckMapper';
import type { VerificationCentrePanelProps } from '../../types/VerificationCentrePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { VerificationCheckCard } from './VerificationCheckCard';

export function VerificationCentrePanel({ api, cacheKey }: VerificationCentrePanelProps) {
  const { centre, refresh } = useVerificationCentre(api, cacheKey);
  return centre.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : centre.isError ? (
    <>
      <Notice tone="danger" title="Checks could not load" message={describeError(centre.error) ?? undefined} />
      <ActionRow actions={[{ label: 'Retry', onPress: () => void centre.refetch() }]} />
    </>
  ) : (
    <>
      <Notice tone="info" title="Checks are optional" message="Other members see which detail was checked, how and when. They never see your documents." />
      {mapVerificationChecks(centre.data).map((check) => (
        <VerificationCheckCard key={check.type.code} check={check} api={api} onChanged={refresh} />
      ))}
    </>
  );
}
