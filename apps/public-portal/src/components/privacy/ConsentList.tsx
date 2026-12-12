import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useConsents } from '../../hooks/useConsents';
import { ConsentCard } from './ConsentCard';
import { PrivacyLoadError } from './PrivacyLoadError';

export function ConsentList() {
  const { consents, views, withdraw, confirmation } = useConsents();
  return consents.isPending ? (
    <ActivityIndicator color={colors.primary} accessibilityLabel="Loading consents" />
  ) : consents.error ? (
    <PrivacyLoadError error={consents.error} onRetry={() => consents.refetch()} />
  ) : views.length === 0 ? (
    <Notice tone="info" title="No consents recorded" />
  ) : (
    <>
      {withdraw.error && <Notice tone="danger" title="The consent was not withdrawn" message={describeError(withdraw.error) ?? undefined} />}
      <ResponsiveGrid>
        {views.map((consent) => (
          <ConsentCard
            key={consent.id}
            consent={consent}
            isConfirming={confirmation.pendingId === consent.id}
            onAsk={() => confirmation.ask(consent.id)}
            onConfirm={() => withdraw.mutate(consent.id)}
            onCancel={confirmation.cancel}
          />
        ))}
      </ResponsiveGrid>
    </>
  );
}
