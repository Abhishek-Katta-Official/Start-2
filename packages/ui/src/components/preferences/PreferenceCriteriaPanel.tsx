import { useState } from 'react';
import { findFieldCriterion, listSectionFields } from '../../mappers/preferenceManagementMapper';
import type { PreferencePanelProps } from '../../types/PreferencePanelProps';
import { SelectField } from '../inputs/SelectField';
import { Notice } from '../feedback/Notice';
import { PreferenceFieldEditor } from './PreferenceFieldEditor';

export function PreferenceCriteriaPanel({ management, preference }: PreferencePanelProps) {
  const [section, setSection] = useState('Basic');
  const sections = (management.configuration.data?.sections ?? []).map((item) => item.code);
  const fields = listSectionFields(management.configuration.data?.fields ?? [], section);
  return (
    <>
      <SelectField label="Section" options={sections} selected={[section]} onChange={(selected) => setSection(selected[0] ?? 'Basic')} />
      {fields.length === 0 && <Notice tone="info" title="No fields in this section" message="Your bureau has not turned on any fields here." />}
      {fields.map((field) => (
        <PreferenceFieldEditor key={`${field.code}-${preference.revision}`} management={management} field={field} criterion={findFieldCriterion(preference.criteria, field)} />
      ))}
    </>
  );
}
