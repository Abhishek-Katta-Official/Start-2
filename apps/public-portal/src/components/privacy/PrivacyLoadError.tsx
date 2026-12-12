import { ActionRow, Notice, describeError } from '@matrimony/ui';
import type { PrivacyLoadErrorProps } from '../../types/PrivacyLoadErrorProps';

export function PrivacyLoadError({ error, onRetry }: PrivacyLoadErrorProps) {
  return (
    <>
      <Notice tone="danger" title="We couldn't load this" message={describeError(error) ?? undefined} />
      <ActionRow actions={[{ label: 'Retry', onPress: onRetry, variant: 'secondary' }]} />
    </>
  );
}
