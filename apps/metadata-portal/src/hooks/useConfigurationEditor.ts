import { useEffect, useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { configurationApi, nullWhenNotFound } from '@matrimony/api-client';
import { useConfigurationActions } from './useConfigurationActions';

export function useConfigurationEditor<TContent>(area: string, key: string, fallback: TContent) {
  const document = useQuery({ queryKey: ['configuration', area, key], queryFn: () => configurationApi.read<TContent>(area, key).catch(nullWhenNotFound) });
  const [value, setValue] = useState<TContent>(fallback);
  useEffect(() => setValue({ ...fallback, ...(document.data?.draft ?? document.data?.published ?? {}) } as TContent), [document.data]);
  const actions = useConfigurationActions<TContent>(area, key);
  return { document, value, setValue, actions, isDirty: JSON.stringify(value) !== JSON.stringify({ ...fallback, ...(document.data?.draft ?? document.data?.published ?? {}) }) };
}
