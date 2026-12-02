import type { MemberFieldConfiguration } from '@matrimony/api-client';

const fallback = (propertyName: string): MemberFieldConfiguration => ({
  propertyName, label: propertyName, controlType: 'text', visible: true, editable: true, required: false, placeholder: null, helpText: null, optionsSource: null, displayOrder: 0, permissionCode: null, isProtected: false,
});

export const mapFieldLookup = (fields: readonly MemberFieldConfiguration[]) => (propertyName: string) =>
  fields.find((field) => field.propertyName === propertyName) ?? fallback(propertyName);
