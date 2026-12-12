import { useState } from 'react';
import { ChoiceChips, ScreenContainer } from '@matrimony/ui';
import { InterestTab } from '../components/interests/InterestTab';
import { ReplyPendingBanner } from '../components/interests/ReplyPendingBanner';
import { ShortlistTab } from '../components/interests/ShortlistTab';
import { RequireSession } from '../components/RequireSession';
import { interestTabs } from '../constants/interestTabs';

function InterestsView() {
  const [selected, setSelected] = useState<string[]>([interestTabs[0]]);
  const tab = selected[0] ?? interestTabs[0];
  return (
    <>
      <ReplyPendingBanner onReplyNow={() => setSelected(['Received'])} />
      <ChoiceChips label="Show" options={interestTabs} selected={[tab]} onChange={(next) => setSelected(next.length > 0 ? next : [tab])} />
      {tab === 'Shortlist' ? <ShortlistTab /> : <InterestTab direction={tab === 'Sent' ? 'Sent' : 'Received'} />}
    </>
  );
}

export default function InterestsScreen() {
  return (
    <ScreenContainer overline="Phase 4 · Engagement" title="Interests" subtitle="Interests you received and sent, and the profiles you shortlisted.">
      <RequireSession>
        <InterestsView />
      </RequireSession>
    </ScreenContainer>
  );
}
