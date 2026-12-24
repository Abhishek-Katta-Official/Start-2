import { useQueries, useQuery } from '@tanstack/react-query';
import { accountApi, branchKeys, bureauApi, nullWhenNotFound } from '@matrimony/api-client';
import { findOwnBranchId } from '../helpers/findOwnBranchId';
import { listScopedBranches } from '../helpers/listScopedBranches';
import type { BureauDirectory } from '../types/BureauDirectory';

export function useBureauDirectory(): BureauDirectory {
  const all = useQuery({ queryKey: branchKeys.finder(), queryFn: bureauApi.listBranches });
  const permissions = useQuery({ queryKey: ['permissions', 'me'], queryFn: accountApi.readPermissions });
  const branches = listScopedBranches(all.data ?? [], permissions.data?.grants ?? []);
  const matchmakers = useQueries({ queries: branches.map((branch) => ({ queryKey: ['matchmakers', branch.id], queryFn: () => bureauApi.listMatchmakers(branch.id) })) });
  const mine = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  return { branches, matchmakers: matchmakers.flatMap((query) => query.data ?? []), myMatchmaker: mine.data ?? null, defaultBranchId: findOwnBranchId(branches, permissions.data?.grants ?? [], mine.data?.branchId) };
}
