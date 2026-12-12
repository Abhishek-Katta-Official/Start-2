import { FormCard, Notice, PremiumButton, TextField, describeError, formatMinorUnits } from '@matrimony/ui';
import { useRefundRequestForm } from '../../hooks/useRefundRequestForm';
import type { PaymentOrderFormProps } from '../../types/PaymentOrderFormProps';

export function RefundRequestForm({ order, onDone }: PaymentOrderFormProps) {
  const { form, mutation, submit } = useRefundRequestForm(order, onDone);
  return (
    <FormCard title="Request a refund" subtitle={`Up to ${formatMinorUnits(order.refundableMinorUnits, order.currency)}. Another person approves it before any money moves.`}>
      <TextField label={`Amount (${order.currency})`} value={form.values.amount} onChangeText={form.bind('amount')} keyboardType="number-pad" isRequired />
      <TextField label="Reason" value={form.values.reason} onChangeText={form.bind('reason')} multiline maxLength={500} isRequired />
      {mutation.error && <Notice tone="danger" title={describeError(mutation.error) ?? 'The refund could not be requested.'} />}
      <PremiumButton label={mutation.isPending ? 'Sending…' : 'Request refund'} variant="gold" onPress={submit} />
    </FormCard>
  );
}
