import { useOtpSignIn } from '../../hooks/useOtpSignIn';
import type { OtpSignInPanelProps } from '../../types/OtpSignInPanelProps';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { OtpSignInFields } from './OtpSignInFields';

export function OtpSignInPanel({ audience, onSignedIn }: OtpSignInPanelProps) {
  const signIn = useOtpSignIn(audience, onSignedIn);
  return (
    <FormCard
      title={signIn.challenge ? 'Enter the code' : audience === 'staff' ? 'Staff sign in' : 'Sign in or register'}
      subtitle={signIn.challenge ? `We sent a 6-digit code to ${signIn.challenge.phoneNumber}.` : 'Use your mobile number. No password needed.'}
    >
      {signIn.error && <Notice tone="danger" title={signIn.error} />}
      {signIn.challenge?.developmentCode && (
        <Notice tone="info" title={`Development code: ${signIn.challenge.developmentCode}`} message="Shown only in Development because no SMS provider is configured yet." />
      )}
      <OtpSignInFields signIn={signIn} />
    </FormCard>
  );
}
