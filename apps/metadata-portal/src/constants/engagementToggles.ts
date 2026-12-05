import type { EngagementToggle } from '../types/EngagementToggle';

export const shortlistToggles: readonly EngagementToggle[] = [
  { key: 'allowNotes', label: 'Members can write private notes' },
  { key: 'allowCustomTags', label: 'Members can create their own tags' },
  { key: 'allowComparison', label: 'Members can compare profiles' },
  { key: 'allowReminders', label: 'Members can set reminders' },
];
