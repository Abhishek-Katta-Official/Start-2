import type { PrivacyChoiceGroupDefinition } from '../types/PrivacyChoiceGroupDefinition';
import { audienceLabels } from './audienceLabels';
import { discoverabilityLabels } from './discoverabilityLabels';

const audiences = Object.values(audienceLabels);

export const privacyChoiceGroups: readonly PrivacyChoiceGroupDefinition[] = [
  { field: 'discoverability', label: 'Who can find my profile', description: 'Decides who sees you in search, matches and recommendations. Hidden removes you from all of them.', options: Object.values(discoverabilityLabels) },
  { field: 'photo', label: 'Who can see my photos', description: 'Members you have blocked never see your photos.', options: audiences },
  { field: 'contact', label: 'Who can see my contact details', description: 'Your phone number and email address.', options: audiences },
  { field: 'onlineStatus', label: 'Who can see when I am online', description: 'The online dot on your profile and in chat.', options: audiences },
  { field: 'lastSeen', label: 'Who can see when I was last seen', description: 'Also decides who sees that you were active recently.', options: audiences },
];
