export interface ChatComposerProps {
  draft: string;
  onChangeDraft: (value: string) => void;
  onSend: () => void;
  isSending: boolean;
}
