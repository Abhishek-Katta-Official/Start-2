import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { branchKeys, bureauApi } from '@matrimony/api-client';
import { filterBranches } from '../helpers/filterBranches';

export function useBranchFinder() {
  const [city, setCity] = useState('');
  const [isOpenNow, setOpenNow] = useState(false);
  const branches = useQuery({ queryKey: branchKeys.finder(), queryFn: bureauApi.listBranches, refetchInterval: 60_000 });
  const cities = [...new Set((branches.data ?? []).map((branch) => branch.city))].sort();
  return { branches, cities, city, setCity, isOpenNow, setOpenNow, found: filterBranches(branches.data ?? [], city, isOpenNow) };
}
