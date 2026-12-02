import type { BasicSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { BasicFormValues } from '../types/forms/BasicFormValues';

export const mapBasicForm = (profile: MyProfile | null): BasicFormValues => ({
  firstName: toTextOrEmpty(profile?.basic.firstName),
  middleName: toTextOrEmpty(profile?.basic.middleName),
  lastName: toTextOrEmpty(profile?.basic.lastName),
  displayName: toTextOrEmpty(profile?.basic.displayName),
  gender: toChipSelection(profile?.basic.gender),
  dateOfBirth: toTextOrEmpty(profile?.basic.dateOfBirth),
  maritalStatus: toChipSelection(profile?.basic.maritalStatus),
  numberOfChildren: toTextOrEmpty(profile?.basic.numberOfChildren),
  childrenLivingWith: toChipSelection(profile?.basic.childrenLivingWith),
});

export const mapBasicRequest = (values: BasicFormValues): BasicSection => ({
  firstName: values.firstName,
  middleName: values.middleName,
  lastName: values.lastName,
  displayName: values.displayName,
  gender: firstOrNull(values.gender),
  dateOfBirth: values.dateOfBirth || null,
  maritalStatus: firstOrNull(values.maritalStatus),
  numberOfChildren: values.maritalStatus.includes('NeverMarried') ? null : toNumberOrNull(values.numberOfChildren),
  childrenLivingWith: values.maritalStatus.includes('NeverMarried') ? null : firstOrNull(values.childrenLivingWith),
});
