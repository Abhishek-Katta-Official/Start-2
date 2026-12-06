export interface PaymentCheckout {
  paymentOrderId: string;
  orderNumber: string;
  status: string;
  gateway: string;
  checkoutUrl: string | null;
}
