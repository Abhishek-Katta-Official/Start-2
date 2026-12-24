import { describeError } from '../../formatting/describeError';
import { shortDate } from '../../formatting/shortDate';
import { useBranchMoveRequest } from '../../hooks/useBranchMoveRequest';
import type { BranchMoveFormProps } from '../../types/BranchMoveFormProps';
import { PremiumButton } from '../actions/PremiumButton';
import { Notice } from '../feedback/Notice';
import { SelectField } from '../inputs/SelectField';
import { TextField } from '../inputs/TextField';
import { FormCard } from '../layout/FormCard';

export function BranchMoveForm({ details, names }: BranchMoveFormProps) {
  const form = useBranchMoveRequest(details);
  const isPlaced = Boolean(details.currentBranchId);
  const change = isPlaced ? form.ask : form.place;
  const targets = names.branches.filter((branch) => branch.tenantId === details.primaryTenant?.tenantId && branch.id !== details.currentBranchId);
  return form.ask.data ? (
    <Notice tone="success" title={`${form.ask.data.toBranchName} was asked to take over this member`} message={`Someone there accepts or declines before ${shortDate(form.ask.data.expiresOn)}. The member was told and can choose to stay.`} />
  ) : (
    <FormCard
      title={isPlaced ? 'Ask to move to another branch' : 'Choose a branch'}
      subtitle={isPlaced ? `Now at ${names.branchName(details.currentBranchId)}. The other branch has to accept, and the member can choose to stay. A branch of another bureau needs a bureau transfer.` : 'This member is not at a branch yet.'}
    >
      {change.error && <Notice tone="danger" title={describeError(change.error) ?? 'This could not be saved.'} />}
      <SelectField label={isPlaced ? 'New branch' : 'Branch'} options={targets.map((branch) => branch.name)} selected={targets.filter((branch) => branch.id === form.branchId).map((branch) => branch.name)} onChange={(selected) => form.setBranchId(targets.find((branch) => branch.name === selected[0])?.id ?? '')} isRequired />
      <TextField label="Reason" value={form.reason} onChangeText={form.setReason} hint="The member will read this. At least 5 characters." multiline maxLength={500} isRequired />
      <PremiumButton label={isPlaced ? 'Ask to move' : 'Save branch'} variant="primary" isDisabled={!form.isReady || change.isPending} onPress={() => change.mutate()} />
    </FormCard>
  );
}
