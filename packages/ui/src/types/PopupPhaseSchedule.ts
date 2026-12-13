import type { MutableRefObject } from 'react';
import type { PopupPhase } from './PopupPhase';

export interface PopupPhaseSchedule {
  isLoading: boolean;
  hasFailed: boolean;
  shownAt: MutableRefObject<number | null>;
  setPhase: (phase: PopupPhase) => void;
}