import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { verificationKeys, verificationReviewApi } from '@matrimony/api-client';

export function useCheckQueue() {
  const queue = useQuery({ queryKey: verificationKeys.queue(), queryFn: verificationReviewApi.listQueue });
  const [selectedId, select] = useState<string | null>(null);
  return { queue, selectedId, select };
}
