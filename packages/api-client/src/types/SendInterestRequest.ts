export interface SendInterestRequest {
  receiverUserId: string;
  message: string | null;
  idempotencyKey?: string | null;
}
