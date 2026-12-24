import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { bureauApi, type Branch } from '@matrimony/api-client';
import { toMatchmakerLabel } from '../helpers/toMatchmakerLabel';
import type { MatchmakerSelection } from '../types/MatchmakerSelection';

export function useMatchmakerSelection(branch: Branch | undefined): MatchmakerSelection {
  const matchmakers = useQuery({ queryKey: ['matchmakers', branch?.id], queryFn: () => bureauApi.listMatchmakers(branch!.id), enabled: !!branch });
  const [selectedNames, select] = useState<string[]>([]);
  const chosen = matchmakers.data?.find((item) => toMatchmakerLabel(item) === selectedNames[0]);
  return { matchmakers, selectedNames, select, matchmaker: chosen?.hasRoom ? chosen : undefined, isChosenFull: chosen?.hasRoom === false };
}
