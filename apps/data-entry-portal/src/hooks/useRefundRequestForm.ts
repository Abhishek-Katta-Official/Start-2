import { paymentsApi } from '@matrimony/api-client';
import type { PaymentOrder } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { mapRefundForm, mapRefundRequest } from '../mappers/paymentDeskMapper';
import { usePaymentMutation } from './usePaymentMutation';

export function useRefundRequestForm(order: PaymentOrder, onDone: () => void) {
  const form = useFormState(mapRefundForm(order));
  const mutation = usePaymentMutation(() => paymentsApi.requestRefund(order.id, mapRefundRequest(form.values)), onDone);
  return { form, mutation, submit: () => mutation.mutate() };
}
