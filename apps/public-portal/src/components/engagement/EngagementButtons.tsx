import { PremiumButton } from '@matrimony/ui';
import type { EngagementProps } from '../../types/EngagementProps';

export function EngagementButtons({ engagement, canShortlist = true }: EngagementProps) {
  return (
    <>
      {canShortlist && <PremiumButton label="Shortlist" variant="secondary" onPress={engagement.shortlist} />}
      {!engagement.isComposing && <PremiumButton label="Send interest" variant="gold" onPress={engagement.compose} />}
    </>
  );
}
