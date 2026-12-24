import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { FormSection, Notice, ResponsiveGrid, SelectField, describeError } from '@matrimony/ui';
import { useBranchFinder } from '../../hooks/useBranchFinder';
import { BranchCard } from './BranchCard';

export function BranchFinder() {
  const finder = useBranchFinder();
  return finder.branches.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : finder.branches.isError ? (
    <Notice tone="danger" title={describeError(finder.branches.error) ?? 'Branches could not load.'} />
  ) : (
    <>
      <FormSection title="Find a branch">
        <SelectField label="City" options={finder.cities} selected={finder.city ? [finder.city] : []} onChange={(selected) => finder.setCity(selected[0] ?? '')} />
        <SelectField label="When" options={['Any time', 'Open now']} selected={[finder.isOpenNow ? 'Open now' : 'Any time']} onChange={(selected) => finder.setOpenNow(selected[0] === 'Open now')} isRequired />
      </FormSection>
      {finder.found.length === 0 && <Notice tone="info" title={finder.isOpenNow ? 'No branch here is open now' : 'No branch here yet'} message="Choose Any time or another city to see more branches." />}
      <ResponsiveGrid>
        {finder.found.map((branch) => <BranchCard key={branch.id} branch={branch} />)}
      </ResponsiveGrid>
    </>
  );
}
