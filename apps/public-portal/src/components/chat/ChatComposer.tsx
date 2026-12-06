import { PremiumButton, TextField } from '@matrimony/ui';
import type { ChatComposerProps } from '../../types/ChatComposerProps';

export function ChatComposer({ draft, onChangeDraft, onSend, isSending }: ChatComposerProps) {
  return (
    <>
      <TextField label="Message" value={draft} onChangeText={onChangeDraft} placeholder="Write a message" maxLength={2000} multiline />
      <PremiumButton label={isSending ? 'Sending…' : 'Send'} onPress={onSend} />
    </>
  );
}
