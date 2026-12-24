import type { VerificationStepProps } from '../../types/VerificationStepProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';

export function VerificationWithdrawForm({ check, changes }: VerificationStepProps) {
  const item = check.latest;
  return (
    <>
      <Notice tone="warning" title="Withdraw this check?" message="Its documents are deleted now, and the badge disappears from your profile if it is showing." />
      {item && !changes.isBusy && <ActionRow actions={[{ label: 'Withdraw and delete documents', onPress: () => changes.withdraw(item) }, { label: 'Keep', onPress: changes.cancel, variant: 'ghost' }]} />}
    </>
  );
}
