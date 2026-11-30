import type { Session } from '@matrimony/api-client';

export interface OtpSignInPanelProps {
  audience: 'member' | 'staff';
  onSignedIn: (session: Session) => void;
}
