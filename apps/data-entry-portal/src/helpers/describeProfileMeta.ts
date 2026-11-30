import type { ProfileCard } from '@matrimony/api-client';
import { humanize } from '@matrimony/ui';

export function describeProfileMeta(card: ProfileCard): string {
  return [card.age ? `${card.age}` : null, card.gender, card.city, card.religion, card.highestEducation, card.occupation, card.maritalStatus ? humanize(card.maritalStatus) : null]
    .filter(Boolean)
    .join(' · ');
}
