import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { onboardingApi } from '@matrimony/api-client';

export function useOnboardingCases() {
  const [status, setStatus] = useState<string>('All');
  const cases = useQuery({ queryKey: ['onboarding', 'cases', status], queryFn: () => onboardingApi.listCases(status === 'All' ? undefined : status) });
  return { status, setStatus, cases };
}
