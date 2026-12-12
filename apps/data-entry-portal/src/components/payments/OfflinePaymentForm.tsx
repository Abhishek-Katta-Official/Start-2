import { ChoiceChips, FormCard, Notice, PremiumButton, TextField, describeError, formatMinorUnits } from '@matrimony/ui';
import { offlinePaymentMethods } from '../../constants/offlinePaymentMethods';
import { useOfflinePaymentForm } from '../../hooks/useOfflinePaymentForm';
import type { PaymentOrderFormProps } from '../../types/PaymentOrderFormProps';

export function OfflinePaymentForm({ order, onDone }: PaymentOrderFormProps) {
  const { form, mutation, submit } = useOfflinePaymentForm(order, onDone);
  return (
    <FormCard title="Record offline payment" subtitle={`${formatMinorUnits(order.amountMinorUnits, order.currency)} received at the branch. A branch admin confirms it before the membership starts.`}>
      <ChoiceChips label="Method" options={Object.keys(offlinePaymentMethods)} selected={form.values.method} onChange={form.bind('method')} isRequired />
      <TextField label="Receipt, cheque or transaction reference" value={form.values.reference} onChangeText={form.bind('reference')} maxLength={100} isRequired />
      <TextField label="Received on (YYYY-MM-DD)" value={form.values.receivedOn} onChangeText={form.bind('receivedOn')} maxLength={10} />
      <TextField label="Note" value={form.values.note} onChangeText={form.bind('note')} multiline maxLength={500} />
      {mutation.error && <Notice tone="danger" title={describeError(mutation.error) ?? 'The payment could not be recorded.'} />}
      <PremiumButton label={mutation.isPending ? 'Recording…' : 'Record payment'} variant="gold" onPress={submit} />
    </FormCard>
  );
}
