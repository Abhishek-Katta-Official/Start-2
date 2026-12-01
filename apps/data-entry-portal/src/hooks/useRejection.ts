import { useState } from 'react';
import type { Rejection } from '../types/Rejection';

export function useRejection(): Rejection {
  const [rejectingId, setRejectingId] = useState<string | null>(null);
  const [reason, changeReason] = useState('');
  const cancel = () => {
    setRejectingId(null);
    changeReason('');
  };
  return { rejectingId, reason, changeReason, begin: setRejectingId, cancel };
}
