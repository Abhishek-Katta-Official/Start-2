import { useQuery } from '@tanstack/react-query';
import { historyApi } from '@matrimony/api-client';
import { startOfToday } from '../helpers/startOfToday';

const isReview = (status: string) => (change: { area: string; field: string; newValue: string | null }) =>
  change.area === 'MemberProfile' && change.field === 'Status' && change.newValue === status;

export function useReviewActivity() {
  const today = useQuery({ queryKey: ['history', 'reviews-today'], queryFn: () => historyApi.list({ since: startOfToday(), take: 500 }) });
  return { approved: (today.data ?? []).filter(isReview('Published')), rejected: (today.data ?? []).filter(isReview('Rejected')) };
}
