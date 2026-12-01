import type { BureauDirectory } from '../types/BureauDirectory';
import type { WalkInForm } from '../types/forms/WalkInForm';

export const emptyWalkIn: WalkInForm = { phoneNumber: '', firstName: '', lastName: '', gender: '', dateOfBirth: '', branchId: '', matchmakerId: '', consent: '' };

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
