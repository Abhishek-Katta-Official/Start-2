import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { FormCard, Notice, PremiumButton, describeError } from '@matrimony/ui';
import type { SubscribeStepProps } from '../../types/SubscribeStepProps';

export function SubscribeStep({ subscription }: SubscribeStepProps) {
  return (
    <FormCard title="3. Subscribe to the bureau service" subtitle="₹9,999 for 180 days. Payment is simulated until Razorpay is connected.">
      {subscription.error && <Notice tone="danger" title={describeError(subscription.error) ?? ''} />}
      {subscription.isPending ? <ActivityIndicator color={colors.primary} /> : <PremiumButton label="Subscribe and assign my matchmaker" variant="gold" onPress={() => subscription.mutate()} />}
    </FormCard>
  );
}
