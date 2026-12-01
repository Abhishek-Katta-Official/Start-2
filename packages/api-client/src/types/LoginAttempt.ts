export interface LoginAttempt {
  attemptedOn: string;
  method: string;
  isSuccessful: boolean;
  failureReason: string | null;
  ipAddress: string | null;
}
