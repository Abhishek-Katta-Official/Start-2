import { profilesApi } from '@matrimony/api-client';
import { PhotoRequestInbox, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';

export default function PhotoRequestsScreen() {
  return (
    <ScreenContainer overline="Profile" title="Photo requests" subtitle="Approve, decline or revoke who can see the photos you share on request.">
      <RequireSession>
        <PhotoRequestInbox api={profilesApi.mine} cacheKey="me" />
      </RequireSession>
    </ScreenContainer>
  );
}
