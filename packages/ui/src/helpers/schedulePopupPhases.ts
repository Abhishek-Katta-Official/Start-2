import { popupTimings } from '../constants/popupTimings';
import type { PopupPhaseSchedule } from '../types/PopupPhaseSchedule';

function showLoader(schedule: PopupPhaseSchedule): void {
  schedule.shownAt.current = Date.now();
  schedule.setPhase('loading');
}

function scheduleLoading(schedule: PopupPhaseSchedule): () => void {
  schedule.setPhase('pending');
  const timers = [
    setTimeout(() => showLoader(schedule), popupTimings.skipBelowMs),
    setTimeout(() => schedule.setPhase('slow'), popupTimings.slowAfterMs),
    setTimeout(() => schedule.setPhase('failed'), popupTimings.failAfterMs),
  ];
  return () => timers.forEach(clearTimeout);
}

function remainingVisibleMs(shownAt: number | null): number {
  return shownAt === null ? 0 : Math.max(0, popupTimings.minimumVisibleMs - (Date.now() - shownAt));
}

function settle(schedule: PopupPhaseSchedule): void {
  schedule.shownAt.current = null;
  schedule.setPhase('ready');
}

function scheduleSettle(schedule: PopupPhaseSchedule): () => void {
  const timer = setTimeout(() => settle(schedule), remainingVisibleMs(schedule.shownAt.current));
  return () => clearTimeout(timer);
}

function showFailure(schedule: PopupPhaseSchedule): () => void {
  schedule.setPhase('failed');
  return () => undefined;
}

export function schedulePopupPhases(schedule: PopupPhaseSchedule): () => void {
  if (schedule.hasFailed) return showFailure(schedule);
  return schedule.isLoading ? scheduleLoading(schedule) : scheduleSettle(schedule);
}