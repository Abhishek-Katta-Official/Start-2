import { useState } from 'react';
import type { AccountCenterProps } from '../types/AccountCenterProps';
import { ContactsTab } from './account/ContactsTab';
import { MyAccountTab } from './account/MyAccountTab';
import { SecurityTab } from './account/SecurityTab';
import { SessionsTab } from './account/SessionsTab';
import { SegmentedTabs } from './SegmentedTabs';

const accountTabs = ['My account', 'Contacts', 'Security', 'Sessions'] as const;

export function AccountCenter({ onSignedOut }: AccountCenterProps) {
  const [tab, setTab] = useState<string>(accountTabs[0]);
  return (
    <>
      <SegmentedTabs tabs={accountTabs} active={tab} onChange={setTab} />
      {tab === 'My account' ? <MyAccountTab /> : tab === 'Contacts' ? <ContactsTab /> : tab === 'Security' ? <SecurityTab onSignedOut={onSignedOut} /> : <SessionsTab />}
    </>
  );
}
