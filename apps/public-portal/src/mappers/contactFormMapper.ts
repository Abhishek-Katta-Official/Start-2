import type { ContactSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { ContactFormValues } from '../types/forms/ContactFormValues';

export const mapContactForm = (profile: MyProfile | null): ContactFormValues => ({
  contactEmail: toTextOrEmpty(profile?.contact.contactEmail),
  alternatePhone: toTextOrEmpty(profile?.contact.alternatePhone),
  incomeVisibility: profile?.contact.incomeVisibility ? [profile.contact.incomeVisibility] : ['Range'],
});

export const mapContactRequest = (values: ContactFormValues): ContactSection => ({
  contactEmail: values.contactEmail,
  alternatePhone: values.alternatePhone,
  incomeVisibility: firstOrNull(values.incomeVisibility),
});
