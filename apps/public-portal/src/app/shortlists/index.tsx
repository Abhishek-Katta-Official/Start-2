import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { ShortlistDashboard } from '../../components/shortlists/ShortlistDashboard';

export default function ShortlistsScreen() {
  return (
    <ScreenContainer overline="Phase 4 · Engagement" title="Shortlists" subtitle="Organise the profiles you like into private lists, with notes, tags, reminders and comparison.">
      <RequireSession>
        <ShortlistDashboard />
      </RequireSession>
    </ScreenContainer>
  );
}
