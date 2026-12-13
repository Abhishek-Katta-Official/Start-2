import { PremiumButton } from '@matrimony/ui';
import type { EngagementButtonsProps } from '../../types/EngagementButtonsProps';

export function EngagementButtons({ engagement, canShortlist = true, personName }: EngagementButtonsProps) {
  const suffix = personName ? ` ${personName}` : '';
  return (
    <>
      {canShortlist && <PremiumButton label="Shortlist" accessibilityLabel={`Shortlist${suffix}`} variant="secondary" onPress={engagement.shortlist} />}
      {!engagement.isComposing && <PremiumButton label="Send interest" accessibilityLabel={`Send interest${personName ? ` to ${personName}` : ''}`} variant="gold" onPress={engagement.compose} />}
    </>
  );
}
