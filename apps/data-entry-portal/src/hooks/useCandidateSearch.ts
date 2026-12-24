import { useState } from 'react';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';
import type { CandidateSearch } from '../types/CandidateSearch';
import { oppositeGender } from '../helpers/oppositeGender';
import { useDebouncedValue } from './useDebouncedValue';

export function useCandidateSearch(memberGender: string | null | undefined): CandidateSearch {
  const [text, setText] = useState('');
  const term = useDebouncedValue(text.trim());
  const request = { gender: oppositeGender(memberGender), text: term || undefined, isPublishedOnly: true, pageSize: 50 };
  const found = useQuery({ queryKey: ['staff-search', 'candidates', request], queryFn: () => profilesApi.searchAsStaff(request), enabled: !!memberGender, placeholderData: keepPreviousData });
  return { text, setText, candidates: found.data?.items ?? [], totalCount: found.data?.totalCount ?? 0, error: found.error };
}
