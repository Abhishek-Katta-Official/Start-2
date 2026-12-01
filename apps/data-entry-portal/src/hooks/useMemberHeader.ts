import type { MyProfile } from '@matrimony/api-client';
import { useActorContext } from './useActorContext';
import { useMemberDirectory } from './useMemberDirectory';

const fullName = (profile: MyProfile | null | undefined) =>
  [profile?.basic.firstName, profile?.basic.lastName].filter(Boolean).join(' ') || null;

export function useMemberHeader(userId: string, profile: MyProfile | null | undefined) {
  const directory = useMemberDirectory();
  const actorContext = useActorContext(directory.bureau);
  const entry = directory.entries.find((item) => item.userId === userId);
  return {
    overline: entry ? `${entry.code} · ${entry.matchmakerId ? `Assigned to ${entry.matchmakerName}` : "Not assigned to a matchmaker"}` : 'Member record',
    title: fullName(profile) ?? entry?.name ?? 'New member',
    actorContext,
  };
}
