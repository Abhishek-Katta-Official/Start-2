import type { PreferencePanelProps } from '../../types/PreferencePanelProps';
import { PreferenceCriteriaPanel } from './PreferenceCriteriaPanel';
import { PreferenceHistoryPanel } from './PreferenceHistoryPanel';
import { PreferenceOverviewPanel } from './PreferenceOverviewPanel';
import { PreferenceVersionsPanel } from './PreferenceVersionsPanel';

export function PreferenceTabContent(props: PreferencePanelProps) {
  const tab = props.management.tab;
  return tab === 'Criteria' ? (
    <PreferenceCriteriaPanel {...props} />
  ) : tab === 'Versions' ? (
    <PreferenceVersionsPanel {...props} />
  ) : tab === 'History' ? (
    <PreferenceHistoryPanel {...props} />
  ) : (
    <PreferenceOverviewPanel {...props} />
  );
}
