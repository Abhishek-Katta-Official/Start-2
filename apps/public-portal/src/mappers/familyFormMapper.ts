import type { FamilySection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { FamilyFormValues } from '../types/forms/FamilyFormValues';

export const mapFamilyForm = (profile: MyProfile | null): FamilyFormValues => ({
  fatherName: toTextOrEmpty(profile?.family.fatherName),
  fatherOccupation: toTextOrEmpty(profile?.family.fatherOccupation),
  motherName: toTextOrEmpty(profile?.family.motherName),
  motherOccupation: toTextOrEmpty(profile?.family.motherOccupation),
  brothers: toTextOrEmpty(profile?.family.brothersCount),
  marriedBrothers: toTextOrEmpty(profile?.family.marriedBrothersCount),
  sisters: toTextOrEmpty(profile?.family.sistersCount),
  marriedSisters: toTextOrEmpty(profile?.family.marriedSistersCount),
  familyStatus: toChipSelection(profile?.family.familyStatus),
  familyIncome: toChipSelection(profile?.family.familyIncomeRange),
  nativePlace: toTextOrEmpty(profile?.family.nativePlace),
  description: toTextOrEmpty(profile?.family.description),
  familyType: toChipSelection(profile?.family.familyType),
  familyValues: toChipSelection(profile?.family.familyValues),
});

export const mapFamilyRequest = (values: FamilyFormValues): FamilySection => ({
  fatherName: values.fatherName,
  fatherOccupation: values.fatherOccupation,
  motherName: values.motherName,
  motherOccupation: values.motherOccupation,
  siblingCount: null,
  brothersCount: toNumberOrNull(values.brothers),
  marriedBrothersCount: toNumberOrNull(values.marriedBrothers),
  sistersCount: toNumberOrNull(values.sisters),
  marriedSistersCount: toNumberOrNull(values.marriedSisters),
  familyStatus: firstOrNull(values.familyStatus),
  familyIncomeRange: firstOrNull(values.familyIncome),
  nativePlace: values.nativePlace,
  description: values.description,
  familyType: firstOrNull(values.familyType),
  familyValues: firstOrNull(values.familyValues),
});
