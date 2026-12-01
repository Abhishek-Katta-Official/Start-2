import { ChoiceChips, FormCard, Notice } from '@matrimony/ui';
import type { BranchStepProps } from '../../types/BranchStepProps';

export function BranchStep({ selection }: BranchStepProps) {
  return (
    <FormCard title="1. Choose a branch" subtitle="Local branches of Sri Lakshmi Marriage Bureau.">
      <ChoiceChips label="Branch" options={selection.branches.data?.map((item) => item.name) ?? []} selected={selection.selectedNames} onChange={selection.select} />
      {selection.branch && <Notice tone="info" title={selection.branch.address} message={selection.branch.phoneNumber} />}
    </FormCard>
  );
}
