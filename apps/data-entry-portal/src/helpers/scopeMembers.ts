import type { BureauDirectory } from '../types/BureauDirectory';
import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';

export const scopeMembers = (entries: MemberDirectoryEntry[], bureau: BureauDirectory) =>
  bureau.myMatchmaker ? entries.filter((entry) => entry.matchmakerId === bureau.myMatchmaker?.id) : entries;
