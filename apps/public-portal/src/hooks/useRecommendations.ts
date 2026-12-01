import { useQuery } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';
import type { RecommendationView } from '../types/RecommendationView';
import { useMyProfile } from './useMyProfile';

export function useRecommendations(): RecommendationView {
  const profile = useMyProfile();
  const isPublished = profile.data?.status === 'Published';
  const recommendations = useQuery({ queryKey: ['recommendations', 'me'], queryFn: matchingApi.listMyRecommendations, enabled: isPublished });
  return { isLoading: profile.isPending, isPublished, recommendations };
}
