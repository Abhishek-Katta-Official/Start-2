import { useState } from 'react';

export function usePrivacyConfirmation() {
  const [pendingId, setPendingId] = useState<string | null>(null);
  return { pendingId, ask: setPendingId, cancel: () => setPendingId(null) };
}
