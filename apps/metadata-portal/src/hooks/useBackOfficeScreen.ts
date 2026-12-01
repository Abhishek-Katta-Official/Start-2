import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { backOfficeApi } from '@matrimony/api-client';
import { backOfficeTabs } from '../constants/backOfficeOptions';
import { useBackOfficeMutations } from './useBackOfficeMutations';

export function useBackOfficeScreen() {
  const cases = useQuery({ queryKey: ['back-office'], queryFn: backOfficeApi.list });
  const [tab, setTab] = useState<string>(backOfficeTabs[0]);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [reason, setReason] = useState('');
  return { cases, tab, setTab, reason, setReason, mutations: useBackOfficeMutations(), selected: cases.data?.find((item) => item.id === selectedId) ?? null, select: setSelectedId };
}
