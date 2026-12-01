import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { bureauApi, type Branch } from '@matrimony/api-client';
import type { MatchmakerSelection } from '../types/MatchmakerSelection';

export function useMatchmakerSelection(branch: Branch | undefined): MatchmakerSelection {
  const matchmakers = useQuery({ queryKey: ['matchmakers', branch?.id], queryFn: () => bureauApi.listMatchmakers(branch!.id), enabled: !!branch });
  const [selectedNames, select] = useState<string[]>([]);
  return { matchmakers, selectedNames, select, matchmaker: matchmakers.data?.find((item) => item.displayName === selectedNames[0]) };
}
