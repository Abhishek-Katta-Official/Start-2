import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { FormCard, Notice, SegmentedTabs, describeError } from '@matrimony/ui';
import { userDetailTabs } from '../../constants/userTabs';
import { describeUser } from '../../helpers/describeUser';
import { useUserDetails } from '../../hooks/useUserDetails';
import type { UserDetailPanelProps } from '../../types/UserDetailPanelProps';
import { AccessTab } from './AccessTab';
import { HistoryTab } from './HistoryTab';
import { OverviewTab } from './OverviewTab';
import { RolesTab } from './RolesTab';
import { SessionsTab } from './SessionsTab';

const tabComponents = { Overview: OverviewTab, Roles: RolesTab, Access: AccessTab, Sessions: SessionsTab, History: HistoryTab } as const;

export function UserDetailPanel({ userId }: UserDetailPanelProps) {
  const view = useUserDetails(userId);
  const [tab, setTab] = useState<string>(userDetailTabs[0]);
  const TabContent = tabComponents[tab as keyof typeof tabComponents];
  return !view.details.data ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <FormCard title={describeUser(view.details.data.summary)} subtitle={`${view.details.data.summary.role} · ${view.details.data.summary.status}`}>
      {view.change.error && <Notice tone="danger" title={describeError(view.change.error) ?? ''} />}
      <SegmentedTabs tabs={userDetailTabs} active={tab} onChange={setTab} />
      <TabContent user={view.details.data} view={view} />
    </FormCard>
  );
}
