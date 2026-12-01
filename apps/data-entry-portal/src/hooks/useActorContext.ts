import { useSession } from '@matrimony/api-client';
import { mapStaffNames } from '../mappers/memberDirectoryMapper';
import type { ActorContext } from '../types/ActorContext';
import type { BureauDirectory } from '../types/BureauDirectory';

export function useActorContext(bureau: BureauDirectory): ActorContext {
  const session = useSession();
  return { myUserId: session?.user.userId, staffNames: mapStaffNames(bureau) };
}
