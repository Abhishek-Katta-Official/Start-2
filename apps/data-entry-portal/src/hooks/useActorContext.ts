import { useSession } from '@matrimony/api-client';
import type { ActorContext } from '../types/ActorContext';

export function useActorContext(): ActorContext {
  const session = useSession();
  return { myUserId: session?.user.userId };
}
