import { FormCard, Notice, PremiumButton, TextField, describeError } from '@matrimony/ui';
import { useSettlementDecision } from '../../hooks/useSettlementDecision';
import type { SettlementDecisionFormProps } from '../../types/SettlementDecisionFormProps';

export function SettlementDecisionForm({ kind, settlementId, onDone }: SettlementDecisionFormProps) {
  const decision = useSettlementDecision(kind, settlementId, onDone);
  return (
    <FormCard
      title={kind === 'refund' ? 'Decide the refund' : 'Confirm the offline payment'}
      subtitle={kind === 'refund' ? 'Approving sends the refund to the gateway. You cannot approve a refund you requested.' : 'Confirm only when the money is in the bureau account. You cannot confirm a payment you recorded.'}
    >
      <TextField label="Note" value={decision.note} onChangeText={decision.changeNote} multiline maxLength={500} />
      {decision.error && <Notice tone="danger" title={describeError(decision.error) ?? 'The decision could not be saved.'} />}
      <PremiumButton label={kind === 'refund' ? 'Approve refund' : 'Confirm payment'} variant="gold" onPress={() => decision.approve.mutate()} />
      <PremiumButton label="Reject" variant="ghost" onPress={() => decision.reject.mutate()} />
    </FormCard>
  );
}
