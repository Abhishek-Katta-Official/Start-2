import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { FormCard, Notice, PremiumButton, describeError } from '@matrimony/ui';
import type { SubscribeStepProps } from '../../types/SubscribeStepProps';

export function SubscribeStep({ subscription }: SubscribeStepProps) {
  return (
    <FormCard title="3. Subscribe to the bureau service" subtitle="₹9,999 for 180 days. You pay on our payment partner's secure page; the service starts once the bank confirms.">
      {subscription.error && <Notice tone="danger" title={describeError(subscription.error) ?? ''} />}
      {subscription.isPending ? <ActivityIndicator color={colors.primary} /> : <PremiumButton label="Assign my matchmaker and pay" variant="gold" onPress={() => subscription.mutate()} />}
    </FormCard>
  );
}
