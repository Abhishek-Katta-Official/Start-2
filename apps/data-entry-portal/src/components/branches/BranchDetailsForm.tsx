import { branchDeskApi } from '@matrimony/api-client';
import { FormCard, Notice, PremiumButton, describeError, useFormState } from '@matrimony/ui';
import { useBranchChange } from '../../hooks/useBranchChange';
import { mapBranchForm, mapUpdateBranchRequest } from '../../mappers/branchFormMapper';
import type { BranchSectionProps } from '../../types/BranchSectionProps';
import { BranchFacts } from './BranchFacts';
import { BranchFields } from './BranchFields';
import { BranchStatusCard } from './BranchStatusCard';

export function BranchDetailsForm({ detail, onSaved }: BranchSectionProps) {
  const form = useFormState(mapBranchForm(detail.branch));
  const change = useBranchChange({ detail, onSaved });
  return (
    <>
      {detail.canEdit ? (
        <FormCard title="Details">
          {change.error && <Notice tone="danger" title={describeError(change.error) ?? 'The branch could not be saved.'} />}
          <BranchFields form={form} />
          <PremiumButton label="Save details" variant="primary" isDisabled={change.isPending} onPress={() => change.mutate(() => branchDeskApi.update(detail.branch.id, mapUpdateBranchRequest(form.values, detail.branch.revision)))} />
        </FormCard>
      ) : (
        <BranchFacts detail={detail} />
      )}
      {detail.allowedActions.length > 0 && <BranchStatusCard detail={detail} onSaved={onSaved} />}
    </>
  );
}
