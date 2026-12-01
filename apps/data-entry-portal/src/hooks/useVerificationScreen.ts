import { useState } from 'react';
import { verificationTabs } from '../constants/verificationTabs';
import { useMemberDirectory } from './useMemberDirectory';
import { useReviewActivity } from './useReviewActivity';
import { useReviewQueue } from './useReviewQueue';

export function useVerificationScreen() {
  const [tab, setTab] = useState<string>(verificationTabs[0]);
  const review = useReviewQueue();
  const activity = useReviewActivity();
  const directory = useMemberDirectory();
  return { tab, setTab, review, activity, members: directory.entries };
}
