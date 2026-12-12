import { useState } from 'react';
import { SegmentedTabs } from '@matrimony/ui';
import { privacyTabs } from '../../constants/privacyTabs';
import { BlockedMembersList } from './BlockedMembersList';
import { ConsentList } from './ConsentList';
import { PrivacyVisibilityPanel } from './PrivacyVisibilityPanel';

export function PrivacyCentre() {
  const [tab, setTab] = useState<string>(privacyTabs[0]);
  return (
    <>
      <SegmentedTabs tabs={privacyTabs} active={tab} onChange={setTab} />
      {tab === 'Blocked' ? <BlockedMembersList /> : tab === 'Consents' ? <ConsentList /> : <PrivacyVisibilityPanel />}
    </>
  );
}
