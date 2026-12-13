import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { useProfileManagement } from '../../hooks/useProfileManagement';
import type { ProfileManagementPanelProps } from '../../types/ProfileManagementPanelProps';
import { ChangeError } from '../members/ChangeError';
import { Notice } from '../feedback/Notice';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { ProfileTabContent } from './ProfileTabContent';
import { SkinTransition } from '../skin/SkinTransition';

export function ProfileManagementPanel({ api, cacheKey, canRestoreArchived = false }: ProfileManagementPanelProps) {
  const management = useProfileManagement(api, cacheKey);
  return management.profile.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !management.profile.data ? (
    <Notice tone="info" title="No matrimonial profile yet" message="Fill in the first profile section to create it." />
  ) : (
    <>
      <SegmentedTabs tabs={management.tabs} active={management.tab} onChange={management.setTab} />
      <ChangeError error={management.action.error} />
      <SkinTransition transitionKey={management.tab} variant="tab">
        <ProfileTabContent management={management} profile={management.profile.data} canRestoreArchived={canRestoreArchived} />
      </SkinTransition>
    </>
  );
}
