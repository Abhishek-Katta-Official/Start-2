export interface PaymentGateway {
  name: string;
  isSimulated: boolean;
  webhookPath: string;
}
