import { ActionRow, FormCard, Notice, StatusBadge } from '@matrimony/ui';
import type { ConsentCardProps } from '../../types/ConsentCardProps';

export function ConsentCard({ consent, isConfirming, onAsk, onConfirm, onCancel }: ConsentCardProps) {
  return (
    <FormCard title={consent.name} subtitle={consent.detail}>
      <StatusBadge label={consent.statusLabel} tone={consent.tone} />
      {consent.canWithdraw && isConfirming ? (
        <>
          <Notice tone="warning" title={`Withdraw consent for ${consent.name}?`} message="We stop using your information for this purpose from now on. Records made before you withdraw are kept as evidence." />
          <ActionRow actions={[{ label: 'Withdraw', onPress: onConfirm }, { label: 'Keep consent', onPress: onCancel, variant: 'secondary' }]} />
        </>
      ) : consent.canWithdraw ? (
        <ActionRow actions={[{ label: 'Withdraw', onPress: onAsk, variant: 'secondary' }]} />
      ) : null}
    </FormCard>
  );
}
