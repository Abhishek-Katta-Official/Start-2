import { useQuery } from '@tanstack/react-query';
import { backOfficeApi, configurationApi, usersApi } from '@matrimony/api-client';
import { usePublishAll } from './usePublishAll';

export function useOverview() {
  const users = useQuery({ queryKey: ['users'], queryFn: usersApi.list });
  const configuration = useQuery({ queryKey: ['configuration', 'list'], queryFn: configurationApi.list });
  const cases = useQuery({ queryKey: ['back-office'], queryFn: backOfficeApi.list });
  const tenants = useQuery({ queryKey: ['tenants'], queryFn: usersApi.listTenants });
  return { users, configuration, cases, tenants, publishAll: usePublishAll(configuration.data) };
}
