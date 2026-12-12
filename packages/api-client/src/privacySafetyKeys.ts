export const privacySafetyKeys = {
  all: ['privacy-safety'] as const,
  preferences: () => [...privacySafetyKeys.all, 'preferences'] as const,
  blocks: () => [...privacySafetyKeys.all, 'blocks'] as const,
  consents: () => [...privacySafetyKeys.all, 'consents'] as const,
  purposes: () => [...privacySafetyKeys.all, 'purposes'] as const,
};
