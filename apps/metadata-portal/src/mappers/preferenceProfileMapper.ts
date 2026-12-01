import type { DataTableRow } from '@matrimony/ui';
import type { PreferenceAllocations } from '../types/config/PreferenceAllocations';
import type { PreferenceProfile } from '../types/config/PreferenceProfile';
import type { PreferenceProfiles } from '../types/config/PreferenceProfiles';

export const countAllocated = (allocations: PreferenceAllocations, profileName: string) =>
  Object.values(allocations.allocations).filter((name) => name === profileName).length;

export const mapProfileRows = (profiles: PreferenceProfiles, allocations: PreferenceAllocations, status: string, onSelect: (name: string) => void): DataTableRow[] =>
  profiles.profiles.map((profile) => ({
    key: profile.name,
    cells: [profile.name, profile.appliesTo, String(countAllocated(allocations, profile.name)), status],
    onPress: () => onSelect(profile.name),
  }));

export const replaceProfile = (profiles: PreferenceProfiles, name: string, patch: Partial<PreferenceProfile>): PreferenceProfiles => ({
  profiles: profiles.profiles.map((profile) => (profile.name === name ? { ...profile, ...patch } : profile)),
});

export const addProfile = (profiles: PreferenceProfiles): PreferenceProfiles => ({
  profiles: [...profiles.profiles, { ...profiles.profiles[0], name: `New profile ${profiles.profiles.length + 1}`, appliesTo: 'Choose who this applies to' }],
});
