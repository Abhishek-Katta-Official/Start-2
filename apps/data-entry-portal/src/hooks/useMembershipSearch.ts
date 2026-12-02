import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { memberAdministrationApi, memberKeys, memberManagementApi } from '@matrimony/api-client';
import { useBureauNames, useFormState } from '@matrimony/ui';
import { emptyMembershipFilters, mapMembershipQuery } from '../mappers/membershipSearchMapper';
import { useDebouncedValue } from './useDebouncedValue';

export function useMembershipSearch() {
  const form = useFormState(emptyMembershipFilters);
  const [page, setPage] = useState(1);
  const names = useBureauNames();
  const tags = useQuery({ queryKey: memberKeys.administration('tags'), queryFn: memberAdministrationApi.listTags });
  const query = mapMembershipQuery(form.values, useDebouncedValue(form.values.text), page, names, tags.data ?? []);
  return { form, page, setPage, names, tags, results: useQuery({ queryKey: memberKeys.list(query), queryFn: () => memberManagementApi.search(query), placeholderData: keepPreviousData }) };
}
