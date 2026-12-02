import { useState } from 'react';
import { ScreenContainer, SegmentedTabs } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { ClosureReviewPanel } from '../components/member-settings/ClosureReviewPanel';
import { FieldConfigurationPanel } from '../components/member-settings/FieldConfigurationPanel';
import { MemberCataloguePanel } from '../components/member-settings/MemberCataloguePanel';
import { NumberSequencesPanel } from '../components/member-settings/NumberSequencesPanel';
import { memberSettingsTabs } from '../mappers/memberSettingsMapper';

function MemberSettings() {
  const [tab, setTab] = useState<string>(memberSettingsTabs[0]);
  return (
    <>
      <SegmentedTabs tabs={memberSettingsTabs} active={tab} onChange={setTab} />
      {tab === 'Sources' ? <MemberCataloguePanel kind="sources" />
        : tab === 'Tags' ? <MemberCataloguePanel kind="tags" />
        : tab === 'Number sequences' ? <NumberSequencesPanel />
        : tab === 'Field configuration' ? <FieldConfigurationPanel />
        : <ClosureReviewPanel />}
    </>
  );
}

export default function MemberSettingsScreen() {
  return (
    <ScreenContainer overline="Member management" title="Member settings" subtitle="Registration sources, tags, member number sequences, member field configuration and closure reviews.">
      <RequirePlatformAdmin>
        <MemberSettings />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
