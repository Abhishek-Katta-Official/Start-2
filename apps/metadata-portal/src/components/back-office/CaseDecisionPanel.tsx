import { ActionRow, FormCard, StatusPill, TextField, humanize } from '@matrimony/ui';
import type { CasePanelProps } from '../../types/CasePanelProps';

export function CaseDecisionPanel({ view }: CasePanelProps) {
  const item = view.selected;
  const decide = (decision: 'Approved' | 'Rejected' | 'Flagged') => item && view.mutations.decide.mutate({ id: item.id, decision, reason: view.reason }, { onSuccess: () => view.setReason('') });
  return !item ? (
    <FormCard title="Selected case" subtitle="Choose a case in the queue to decide it." />
  ) : (
    <FormCard title={humanize(item.type)} subtitle={item.summary}>
      <StatusPill label={item.status} />
      {item.resolution && <StatusPill label={item.resolution} />}
      <TextField label="Reason (required to reject or flag)" value={view.reason} onChangeText={view.setReason} multiline />
      <ActionRow actions={[
        { label: 'Approve', onPress: () => decide('Approved') },
        { label: 'Reject', onPress: () => decide('Rejected') },
        { label: 'Flag', onPress: () => decide('Flagged'), variant: 'ghost' },
      ]} />
    </FormCard>
  );
}
