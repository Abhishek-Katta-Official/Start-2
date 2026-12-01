import type { PreferenceProfiles } from '../types/config/PreferenceProfiles';

export const preferenceOptions = {
  photoVisibility: ['Everyone', 'Members only', 'Accepted interests only'],
  contactVisibility: ['After interest accepted', 'Paid members', 'Never'],
  channels: ['In-app', 'SMS', 'WhatsApp', 'Email'],
} as const;

export const defaultPreferenceProfiles: PreferenceProfiles = {
  profiles: [
    { name: 'Member default', appliesTo: 'All new members', photoVisibility: 'Members only', contactVisibility: 'After interest accepted', channels: ['In-app', 'SMS'], language: 'English', matchmakerMayAct: false, memberMayChange: true },
    { name: 'Assisted member', appliesTo: 'Bureau-assisted members', photoVisibility: 'Members only', contactVisibility: 'After interest accepted', channels: ['In-app', 'SMS', 'WhatsApp'], language: 'Telugu', matchmakerMayAct: true, memberMayChange: false },
    { name: 'Staff default', appliesTo: 'All staff', photoVisibility: 'Members only', contactVisibility: 'Never', channels: ['In-app', 'Email'], language: 'English', matchmakerMayAct: false, memberMayChange: true },
  ],
};

export const emptyAllocations = { allocations: {} as Record<string, string> };
