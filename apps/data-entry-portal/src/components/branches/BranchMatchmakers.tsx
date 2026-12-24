import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useMatchmakerRecords } from '../../hooks/useMatchmakerRecords';
import type { BranchSectionProps } from '../../types/BranchSectionProps';
import { MatchmakerRecordCard } from './MatchmakerRecordCard';
import { NewMatchmakerForm } from './NewMatchmakerForm';

export function BranchMatchmakers({ detail }: BranchSectionProps) {
  const records = useMatchmakerRecords(detail.branch.id);
  const error = records.change.error ?? records.list.error;
  return (
    <>
      {error && <Notice tone="danger" title={describeError(error) ?? 'The matchmakers could not be loaded.'} />}
      {records.list.isPending && <ActivityIndicator color={colors.primary} />}
      {records.list.data?.length === 0 && <Notice tone="info" title="No matchmakers at this branch yet" />}
      <ResponsiveGrid>
        {(records.list.data ?? []).map((record) => <MatchmakerRecordCard key={`${record.id}-${record.status}-${record.revision}`} record={record} records={records} />)}
      </ResponsiveGrid>
      {detail.branch.status === 'Active' && <NewMatchmakerForm key={records.list.data?.length ?? 0} detail={detail} records={records} />}
    </>
  );
}
