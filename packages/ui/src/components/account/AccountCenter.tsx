import { useState } from 'react';
import type { AccountCenterProps } from '../../types/AccountCenterProps';
import { ContactsTab } from './ContactsTab';
import { MyAccountTab } from './MyAccountTab';
import { SecurityTab } from './SecurityTab';
import { SessionsTab } from './SessionsTab';
import { SegmentedTabs } from '../navigation/SegmentedTabs';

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
