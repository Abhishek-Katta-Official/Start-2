import { verificationApi } from '@matrimony/api-client';
import { ScreenContainer, VerificationCentrePanel } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';

export default function VerificationScreen() {
  return (
    <ScreenContainer overline="My profile" title="Verification" subtitle="Have your age, education or job compared with a document, so families can trust what they read.">
      <RequireSession>
        <VerificationCentrePanel api={verificationApi.mine} cacheKey="me" />
      </RequireSession>
    </ScreenContainer>
  );
}
