import { useQuery } from '@tanstack/react-query';
import { historyApi, profilesApi, useSession } from '@matrimony/api-client';
import { scopeMembers } from '../helpers/scopeMembers';
import { useInterestsToAnswer } from './useInterestsToAnswer';
import { useMemberDirectory } from './useMemberDirectory';

export function useWorkspace() {
  const myUserId = useSession()?.user.userId;
  const directory = useMemberDirectory();
  const queue = useQuery({ queryKey: ['review-queue'], queryFn: profilesApi.listReviewQueue });
  const myEdits = useQuery({ queryKey: ['history', 'mine', myUserId], queryFn: () => historyApi.list({ changedBy: myUserId, take: 300 }), enabled: !!myUserId });
  const interestsToAnswer = useInterestsToAnswer(directory.bureau.myMatchmaker ? scopeMembers(directory.entries, directory.bureau).map((entry) => entry.userId) : []);
  return { directory, queue, myEdits, interestsToAnswer, members: scopeMembers(directory.entries, directory.bureau) };
}
