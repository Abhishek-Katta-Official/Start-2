import { paymentAdministrationApi } from '@matrimony/api-client';
import type { PaymentOrder } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { emptyOfflinePaymentForm, mapOfflineRecording } from '../mappers/paymentDeskMapper';
import { usePaymentMutation } from './usePaymentMutation';

export function useOfflinePaymentForm(order: PaymentOrder, onDone: () => void) {
  const form = useFormState(emptyOfflinePaymentForm());
  const mutation = usePaymentMutation(() => paymentAdministrationApi.recordOfflinePayment(order.id, mapOfflineRecording(form.values, order)), onDone);
  return { form, mutation, submit: () => mutation.mutate() };
}
