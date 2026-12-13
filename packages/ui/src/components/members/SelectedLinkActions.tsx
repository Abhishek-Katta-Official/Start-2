import { humanize } from '../../formatting/humanize';
import type { SelectedLinkActionsProps } from '../../types/SelectedLinkActionsProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function SelectedLinkActions({ users, link }: SelectedLinkActionsProps) {
  return (
    <FormCard title={`${humanize(link.relationshipType)} · ${humanize(link.status)}`}>
      {link.isPrimary && <Notice tone="warning" title="This is the primary manager" message="Make someone else primary first, or the membership would be left without a manager and revoking will be refused." />}
      <TextField label="Reason for revoking" value={users.form.values.reason} onChangeText={users.form.bind('reason')} />
      <ActionRow actions={[
        ...(link.status === 'Active' && !link.isPrimary ? [{ label: 'Make primary manager', onPress: () => users.makePrimary(link) }] : []),
        ...(link.status === 'Pending' ? [{ label: 'New invitation code', onPress: () => users.resend(link) }] : []),
        ...(link.status !== 'Revoked' ? [{ label: 'Revoke access', onPress: () => users.revoke(link), variant: 'secondary' as const }] : []),
        { label: 'Close', onPress: () => users.setSelected(null), variant: 'ghost' as const },
      ]} />
    </FormCard>
  );
}
