import { useState } from 'react';
import type { EducationRecord } from '@matrimony/api-client';
import { educationColumns, mapEducationRows } from '../../mappers/profileManagementMapper';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { DataTable } from '../display/DataTable';
import { EducationForm } from './EducationForm';

export function ProfileEducationPanel({ management, profile }: ProfilePanelProps) {
  const [selected, setSelected] = useState<EducationRecord | null>(null);
  return (
    <>
      <DataTable title="Qualifications" columns={educationColumns} rows={mapEducationRows(profile.educations, setSelected)} emptyMessage="No qualifications yet." hasStatusColumn={false} />
      <EducationForm key={selected?.id ?? `new-${profile.educations.length}`} management={management} record={selected} nextOrder={profile.educations.length} onDone={() => setSelected(null)} />
    </>
  );
}
