export interface MatchmakerChangeRequestFormProps {
  onSend: (reason: string) => void;
  onCancel: () => void;
  isBusy: boolean;
}
