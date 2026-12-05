import { useState } from 'react';
import { useMutation } from '@tanstack/react-query';
import { shortlistListsApi } from '@matrimony/api-client';
import { toggleValue } from '../helpers/toggleValue';

export function useShortlistComparison() {
  const [selected, setSelected] = useState<string[]>([]);
  const compare = useMutation({ mutationFn: () => shortlistListsApi.compare(selected) });
  const toggle = (itemId: string) => setSelected((current) => toggleValue(current, itemId));
  return { selected, toggle, compare, clear: () => setSelected([]) };
}
