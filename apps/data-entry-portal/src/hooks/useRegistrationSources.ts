import { useQuery } from '@tanstack/react-query';
import { memberAdministrationApi, memberKeys } from '@matrimony/api-client';

export function useRegistrationSources() {
  return useQuery({ queryKey: memberKeys.administration('sources'), queryFn: memberAdministrationApi.listSources });
}
