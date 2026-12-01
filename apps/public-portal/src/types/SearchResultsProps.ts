import type { UseMutationResult } from '@tanstack/react-query';
import type { ProfileSearchRequest, ProfileSearchResponse } from '@matrimony/api-client';

export interface SearchResultsProps {
  search: UseMutationResult<ProfileSearchResponse, Error, ProfileSearchRequest>;
}
