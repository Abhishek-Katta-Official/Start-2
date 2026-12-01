import type { Session } from '@matrimony/api-client';

export interface RegisterPanelProps {
  onRegistered: (session: Session) => void;
  onSignIn: () => void;
}
