import { router } from 'expo-router';
import { FormCard, Notice, PremiumButton, TextField } from '@matrimony/ui';
import type { EngagementProps } from '../../types/EngagementProps';

export function EngagementPanel({ engagement }: EngagementProps) {
  return (
    <>
      {engagement.isComposing && (
        <FormCard title="Send an interest" subtitle="Add a short, friendly message (optional). They can accept or decline.">
          <TextField label="Message" value={engagement.message} onChangeText={engagement.changeMessage} multiline maxLength={500} />
          <PremiumButton label={engagement.isBusy ? 'Sending…' : 'Send interest'} variant="gold" onPress={engagement.send} />
          <PremiumButton label="Cancel" variant="ghost" onPress={engagement.cancel} />
        </FormCard>
      )}
      {engagement.feedback && <Notice tone={engagement.feedback.tone} title={engagement.feedback.title} />}
      {engagement.feedback?.canUpgrade && <PremiumButton label="See plans" variant="gold" onPress={() => router.navigate('/plans')} />}
    </>
  );
}
