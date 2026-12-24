import { useEffect, useState } from 'react';

export function useOpenedAtSequence(lastSequence: number | undefined): number {
  const [openedAt, setOpenedAt] = useState<number | null>(null);
  useEffect(() => {
    if (openedAt === null && lastSequence !== undefined) setOpenedAt(lastSequence);
  }, [openedAt, lastSequence]);
  return openedAt ?? Number.MAX_SAFE_INTEGER;
}
