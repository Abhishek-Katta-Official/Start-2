import { useQuery } from '@tanstack/react-query';
import { bureauApi, useSession } from '@matrimony/api-client';
import type { ActorContext } from '../types/ActorContext';

export function useActorContext(): ActorContext {
  const session = useSession();
  const records = useQuery({ queryKey: ['matchmakers', 'records'], queryFn: bureauApi.listMatchmakerRecords });
  return { myUserId: session?.user.userId, staffNames: new Map((records.data ?? []).map((record) => [record.userId, record.displayName])) };
}
