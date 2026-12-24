import { useState } from 'react';
import { Notice, PremiumButton } from '@matrimony/ui';
import type { BranchTabContentProps } from '../../types/BranchTabContentProps';
import { BranchDetailsForm } from './BranchDetailsForm';
import { BranchHoursEditor } from './BranchHoursEditor';

export function BranchEditor({ tab, detail }: BranchTabContentProps) {
  const [opened, setOpened] = useState(detail);
  const Section = tab === 'Opening hours' ? BranchHoursEditor : BranchDetailsForm;
  return (
    <>
      {detail.branch.revision > opened.branch.revision && (
        <>
          <Notice tone="info" title="Someone else changed this branch" message="Load the latest version before you save. What you typed here is replaced." />
          <PremiumButton label="Load the latest" variant="secondary" onPress={() => setOpened(detail)} />
        </>
      )}
      <Section key={opened.branch.revision} detail={opened} onSaved={setOpened} />
    </>
  );
}
