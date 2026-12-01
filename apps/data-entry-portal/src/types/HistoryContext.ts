import type { ActorContext } from './ActorContext';
import type { MemberDirectoryEntry } from './MemberDirectoryEntry';

export interface HistoryContext {
  actors: ActorContext;
  members: MemberDirectoryEntry[];
}
