import { useState } from 'react';
import { historyTabs } from '../constants/historyTabs';
import { useActorContext } from './useActorContext';
import { useHistoryQuery } from './useHistoryQuery';
import { useMemberDirectory } from './useMemberDirectory';

export function useHistoryScreen() {
  const [tab, setTab] = useState<string>(historyTabs[0]);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const query = useHistoryQuery(tab);
  const directory = useMemberDirectory();
  const actorContext = useActorContext(directory.bureau);
  return { tab, setTab, query, directory, actorContext, selected: query.changes.find((change) => change.id === selectedId) ?? null, select: setSelectedId };
}
