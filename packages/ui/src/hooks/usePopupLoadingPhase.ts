import { useEffect, useRef, useState } from 'react';
import { schedulePopupPhases } from '../helpers/schedulePopupPhases';
import type { PopupPhase } from '../types/PopupPhase';

export function usePopupLoadingPhase(isLoading: boolean, hasFailed: boolean): PopupPhase {
  const [phase, setPhase] = useState<PopupPhase>(isLoading ? 'pending' : 'ready');
  const shownAt = useRef<number | null>(null);
  useEffect(() => schedulePopupPhases({ isLoading, hasFailed, shownAt, setPhase }), [isLoading, hasFailed]);
  return phase;
}