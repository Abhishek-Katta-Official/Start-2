export interface Rejection {
  rejectingId: string | null;
  reason: string;
  changeReason: (value: string) => void;
  begin: (profileId: string) => void;
  cancel: () => void;
}
