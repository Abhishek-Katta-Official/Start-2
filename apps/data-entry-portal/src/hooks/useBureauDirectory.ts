import { useQueries, useQuery } from '@tanstack/react-query';
import { bureauApi, nullWhenNotFound } from '@matrimony/api-client';
import type { BureauDirectory } from '../types/BureauDirectory';

export function useBureauDirectory(): BureauDirectory {
  const branches = useQuery({ queryKey: ['branches'], queryFn: bureauApi.listBranches });
  const matchmakers = useQueries({ queries: (branches.data ?? []).map((branch) => ({ queryKey: ['matchmakers', branch.id], queryFn: () => bureauApi.listMatchmakers(branch.id) })) });
  const mine = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  return { branches: branches.data ?? [], matchmakers: matchmakers.flatMap((query) => query.data ?? []), myMatchmaker: mine.data ?? null };
}
