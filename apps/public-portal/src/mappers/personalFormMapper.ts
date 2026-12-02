import type { MyProfile, PersonalSection } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { PersonalFormValues } from '../types/forms/PersonalFormValues';

export const mapPersonalForm = (profile: MyProfile | null): PersonalFormValues => ({
  height: toTextOrEmpty(profile?.personal.heightCm),
  motherTongue: toChipSelection(profile?.personal.motherTongue),
  country: profile?.personal.country ?? 'India',
  state: toChipSelection(profile?.personal.state),
  city: toChipSelection(profile?.personal.city),
  physicalStatus: toTextOrEmpty(profile?.personal.physicalStatus),
  headline: toTextOrEmpty(profile?.personal.headline),
});

export const mapPersonalRequest = (values: PersonalFormValues): PersonalSection => ({
  heightCm: toNumberOrNull(values.height),
  motherTongue: firstOrNull(values.motherTongue),
  country: values.country || null,
  state: firstOrNull(values.state),
  city: firstOrNull(values.city),
  physicalStatus: values.physicalStatus,
  headline: values.headline,
});
