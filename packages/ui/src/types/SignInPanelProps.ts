import type { Session } from '@matrimony/api-client';
import type { AuthAudience } from './AuthAudience';

export interface SignInPanelProps {
  audience: AuthAudience;
  onSignedIn: (session: Session) => void;
  onForgotPassword?: () => void;
  onRegister?: () => void;
}
