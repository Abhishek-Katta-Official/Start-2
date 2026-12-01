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
  siblings: toTextOrEmpty(profile?.family.siblingCount),
  familyType: toChipSelection(profile?.family.familyType),
  familyValues: toChipSelection(profile?.family.familyValues),
});

export const mapFamilyRequest = (values: FamilyFormValues): FamilySection => ({
  fatherName: values.fatherName,
  fatherOccupation: values.fatherOccupation,
  motherName: values.motherName,
  motherOccupation: values.motherOccupation,
  siblingCount: toNumberOrNull(values.siblings),
  familyType: firstOrNull(values.familyType),
  familyValues: firstOrNull(values.familyValues),
});
