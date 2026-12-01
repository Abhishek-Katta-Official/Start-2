import type { BasicSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { BasicFormValues } from '../types/forms/BasicFormValues';

export const mapBasicForm = (profile: MyProfile | null): BasicFormValues => ({
  firstName: toTextOrEmpty(profile?.basic.firstName),
  lastName: toTextOrEmpty(profile?.basic.lastName),
  gender: toChipSelection(profile?.basic.gender),
  dateOfBirth: toTextOrEmpty(profile?.basic.dateOfBirth),
  maritalStatus: toChipSelection(profile?.basic.maritalStatus),
});

export const mapBasicRequest = (values: BasicFormValues): BasicSection => ({
  firstName: values.firstName,
  lastName: values.lastName,
  gender: firstOrNull(values.gender),
  dateOfBirth: values.dateOfBirth || null,
  maritalStatus: firstOrNull(values.maritalStatus),
});
