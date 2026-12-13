import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { usePreferenceManagement } from '../../hooks/usePreferenceManagement';
import type { PreferenceManagementPanelProps } from '../../types/PreferenceManagementPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { ChangeError } from '../members/ChangeError';
import { Notice } from '../feedback/Notice';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { PreferenceTabContent } from './PreferenceTabContent';
import { SkinTransition } from '../skin/SkinTransition';

export function PreferenceManagementPanel({ api, cacheKey }: PreferenceManagementPanelProps) {
  const management = usePreferenceManagement(api, cacheKey);
  return management.preference.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !management.preference.data ? (
    <>
      <Notice tone="info" title="No partner preferences yet" message="Create a draft. Nothing is used for matching until you activate it." />
      <ChangeError error={management.action.error} />
      <ActionRow actions={[{ label: 'Create my preferences', onPress: () => management.run(() => api.create()), variant: 'gold' }]} />
    </>
  ) : (
    <>
      <SegmentedTabs tabs={management.tabs} active={management.tab} onChange={management.setTab} />
      <ChangeError error={management.action.error} />
      <SkinTransition transitionKey={management.tab} variant="tab">
        <PreferenceTabContent management={management} preference={management.preference.data} />
      </SkinTransition>
    </>
  );
}
