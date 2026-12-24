import { SelectField, FormCard, Notice, describeOpening } from '@matrimony/ui';
import type { BranchStepProps } from '../../types/BranchStepProps';

export function BranchStep({ selection }: BranchStepProps) {
  return (
    <FormCard title="1. Choose a branch" subtitle="Your matchmaker works from here, and you can visit.">
      <SelectField label="Branch" options={selection.branches.data?.map((item) => item.name) ?? []} selected={selection.selectedNames} onChange={selection.select} />
      {selection.branch && <Notice tone="info" title={selection.branch.address} message={`${describeOpening(selection.branch.opening)}. ${selection.branch.phoneNumber}`} />}
    </FormCard>
  );
}
