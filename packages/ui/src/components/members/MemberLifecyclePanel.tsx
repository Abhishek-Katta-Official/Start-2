import { useMemberLifecycle } from '../../hooks/useMemberLifecycle';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

export function MemberLifecyclePanel({ details }: MemberPanelProps) {
  const lifecycle = useMemberLifecycle(details);
  return lifecycle.actions.length === 0 ? null : (
    <FormCard title="Membership status" subtitle="Every change needs a reason and is kept in the status history.">
      <ChangeError error={lifecycle.change.error} />
      <FormSection title="Reason">
        <TextField label="Reason code" value={lifecycle.form.values.reasonCode} onChangeText={lifecycle.form.bind('reasonCode')} placeholder="PROFILE_REVIEW" isRequired />
        <TextField label="Remarks" value={lifecycle.form.values.remarks} onChangeText={lifecycle.form.bind('remarks')} />
      </FormSection>
      <ActionRow actions={lifecycle.actions} />
    </FormCard>
  );
}
