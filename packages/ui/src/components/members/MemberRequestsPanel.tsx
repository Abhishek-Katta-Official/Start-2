import { useMemberRequests } from '../../hooks/useMemberRequests';
import { mapRequestRows, requestColumns } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

const requestTypes = ['Close', 'Delete', 'Anonymize'];

export function MemberRequestsPanel({ details }: MemberPanelProps) {
  const requests = useMemberRequests(details.member.id);
  const selected = requests.selected;
  return (
    <>
      <ChangeError error={requests.change.error} />
      <DataTable title="Closure and deletion requests" columns={requestColumns} rows={mapRequestRows(requests.requests.data ?? [], requests.setSelected)} emptyMessage="No requests." />
      {selected && can(details, 'ReviewDeletion') && <ActionRow actions={[
        { label: 'Approve', onPress: () => requests.review(selected, 'Approve') },
        { label: 'Reject', onPress: () => requests.review(selected, 'Reject'), variant: 'secondary' },
        { label: 'Mark completed by Privacy', onPress: () => requests.review(selected, 'Complete'), variant: 'ghost' },
      ]} />}
      <FormCard title="Request closure or deletion" subtitle="Closing stops the membership; deletion and anonymisation are completed by the privacy team after review. Financial records are kept as required.">
        <FormSection title="Request">
          <SelectField label="Type" options={requestTypes} selected={[requests.form.values.kind]} onChange={(chosen) => requests.form.bind('kind')(chosen[0] ?? 'Close')} isRequired />
          <TextField label="Reason" value={requests.form.values.reasonCode} onChangeText={requests.form.bind('reasonCode')} placeholder="Found a match" isRequired />
          <TextField label="Remarks" value={requests.form.values.remarks} onChangeText={requests.form.bind('remarks')} />
        </FormSection>
        <ActionRow actions={[{ label: requests.change.isBusy ? 'Sending…' : 'Send request', onPress: requests.request }]} />
      </FormCard>
    </>
  );
}
