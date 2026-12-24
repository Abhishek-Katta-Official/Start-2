import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import { useWorkload } from '../../hooks/useWorkload';
import { DeskWorkloadCard } from './DeskWorkloadCard';

export function DeskWorkload() {
  const codes = useMyPermissionCodes();
  const canView = codes.includes('MATCHMAKER.ASSIGNMENT.VIEW');
  const { workload, save } = useWorkload(canView);
  const error = workload.error ?? save.error;
  return codes.length > 0 && !canView ? (
    <Notice tone="info" title="Only supervisors see the workload" message="Your own members are under My members." />
  ) : (
    <>
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      {workload.isPending && <ActivityIndicator color={colors.primary} />}
      {workload.data?.length === 0 && <Notice tone="info" title="No matchmakers in your branches" />}
      <ResponsiveGrid>
        {(workload.data ?? []).map((row) => <DeskWorkloadCard key={`${row.matchmakerId}-${row.capacityLimit}`} row={row} canEdit={codes.includes('MATCHMAKER.CAPACITY.MANAGE')} isBusy={save.isPending} onSave={(limit) => save.mutate({ matchmakerId: row.matchmakerId, limit })} />)}
      </ResponsiveGrid>
    </>
  );
}
