import type { RegisterMemberRequest } from '@matrimony/api-client';
import type { FamilyRegistrationValues } from '../types/forms/FamilyRegistrationValues';

export const familyRegistrationSteps = ['Who', 'Access', 'Consent', 'Done'] as const;

export const familyAccessOptions = ['Can manage membership', 'Can edit profile', 'Receives notifications'] as const;

export const familyConsentOptions = ['I accept the terms', 'I accept the privacy policy', 'Send offers and news (optional)'] as const;

export const emptyFamilyRegistration: FamilyRegistrationValues = {
  displayName: '',
  profileFor: 'Daughter',
  relationship: 'Parent',
  access: ['Can manage membership', 'Receives notifications'],
  consents: [],
};

export const mapFamilyRegistration = (values: FamilyRegistrationValues, memberUserId: string, idempotencyKey: string): RegisterMemberRequest => ({
  registrationKind: 'FamilyManaged',
  registrationChannel: 'Web',
  memberUserId,
  profileFor: values.profileFor,
  managerRelationship: values.relationship,
  canManageMembership: values.access.includes('Can manage membership'),
  canEditProfile: values.access.includes('Can edit profile'),
  canReceiveNotifications: values.access.includes('Receives notifications'),
  consents: [
    { consentType: 'Terms', isGranted: values.consents.includes('I accept the terms') },
    { consentType: 'Privacy', isGranted: values.consents.includes('I accept the privacy policy') },
    { consentType: 'Marketing', isGranted: values.consents.includes('Send offers and news (optional)') },
  ],
  idempotencyKey,
});
