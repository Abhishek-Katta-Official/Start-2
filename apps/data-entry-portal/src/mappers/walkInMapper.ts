import type { RegisterMemberRequest } from '@matrimony/api-client';
import type { BureauDirectory } from '../types/BureauDirectory';
import type { WalkInForm } from '../types/forms/WalkInForm';

export const emptyWalkIn: WalkInForm = { phoneNumber: '', firstName: '', lastName: '', gender: '', dateOfBirth: '', branchId: '', matchmakerId: '', consent: '', externalReference: '', sourceCode: 'WALK_IN' };

export const withBureauDefaults = (values: WalkInForm, bureau: BureauDirectory): WalkInForm => ({
  ...values,
  branchId: values.branchId || bureau.myMatchmaker?.branchId || '',
  matchmakerId: values.matchmakerId || bureau.myMatchmaker?.id || '',
});

export const mapWalkInBasic = (values: WalkInForm) => ({
  firstName: values.firstName.trim() || null,
  lastName: values.lastName.trim() || null,
  gender: values.gender || null,
  dateOfBirth: values.dateOfBirth.trim() || null,
  maritalStatus: null,
});

export const listBranchMatchmakers = (bureau: BureauDirectory, branchId: string) =>
  bureau.matchmakers.filter((matchmaker) => matchmaker.branchId === branchId);

export const mapWalkInMembership = (userId: string, values: WalkInForm): RegisterMemberRequest => ({
  registrationKind: 'BureauAssisted',
  registrationChannel: 'Branch',
  memberSourceCode: values.sourceCode || 'WALK_IN',
  externalMemberReference: values.externalReference.trim() || null,
  memberUserId: userId,
  profileFor: 'Client',
  branchId: values.branchId || null,
  consents: values.consent ? [{ consentType: 'Terms', isGranted: true }, { consentType: 'Privacy', isGranted: true }] : [],
});
