import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, SegmentedTabs, describeError } from '@matrimony/ui';
import { branchTabs } from '../../constants/branchTabs';
import { useBranchDetail } from '../../hooks/useBranchDetail';
import type { BranchViewProps } from '../../types/BranchViewProps';
import { BranchSummary } from './BranchSummary';
import { BranchTabContent } from './BranchTabContent';

export function BranchView({ branchId }: BranchViewProps) {
  const detail = useBranchDetail(branchId);
  const [tab, setTab] = useState<string>(branchTabs[0]);
  return detail.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : detail.isError ? (
    <Notice tone="danger" title={describeError(detail.error) ?? 'This branch could not be loaded.'} />
  ) : (
    <>
      <BranchSummary detail={detail.data} />
      <SegmentedTabs tabs={branchTabs} active={tab} onChange={setTab} />
      <BranchTabContent key={`${tab}-${detail.data.branch.revision}`} tab={tab} detail={detail.data} />
    </>
  );
}
