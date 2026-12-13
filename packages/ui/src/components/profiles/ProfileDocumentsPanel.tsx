import { profileOptions } from '../../constants/profileOptions';
import { useProfileDocuments } from '../../hooks/useProfileDocuments';
import { documentColumns, mapDocumentRows } from '../../mappers/profileManagementMapper';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';

export function ProfileDocumentsPanel({ management }: ProfilePanelProps) {
  const documents = useProfileDocuments(management);
  const selected = documents.selected;
  return (
    <>
      <DataTable title="Private documents" columns={documentColumns} rows={mapDocumentRows(documents.documents.data ?? [], documents.setSelected)} emptyMessage="No documents uploaded." />
      {selected && <ActionRow actions={[{ label: `Open ${selected.fileName}`, onPress: () => documents.open(selected) }, { label: 'Delete', onPress: () => documents.remove(selected), variant: 'ghost' }]} />}
      <FormCard title="Upload a document" subtitle="PDF, JPG or PNG up to 10 MB. Documents are private: only you, your delegates and authorised bureau staff can open them.">
        <SelectField label="Document type" options={profileOptions.documentTypes} selected={documents.kind} onChange={documents.setKind} />
        <ActionRow actions={[{ label: 'Choose a file', onPress: documents.upload }]} />
      </FormCard>
    </>
  );
}
