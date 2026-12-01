import { sessionStore, type Session } from '@matrimony/api-client';

export function acceptSession(session: Session, audience: 'member' | 'staff'): Session {
  if (audience === 'staff' && !session.user.isStaff) throw new Error('This portal is for bureau staff. Members should use the Public Portal.');
  sessionStore.save(session);
  return session;
}
