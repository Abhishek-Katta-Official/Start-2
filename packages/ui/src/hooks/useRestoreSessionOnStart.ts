import { useEffect } from 'react';
import { restoreSession } from '@matrimony/api-client';

export function useRestoreSessionOnStart() {
  useEffect(() => {
    void restoreSession();
  }, []);
}
