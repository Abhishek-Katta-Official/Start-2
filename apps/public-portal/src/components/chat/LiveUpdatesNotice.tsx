import { Notice } from '@matrimony/ui';
import { useLiveUpdatesPaused } from '../../hooks/useLiveUpdatesPaused';

export function LiveUpdatesNotice() {
  return useLiveUpdatesPaused() ? <Notice tone="info" title="Live updates paused, refreshing every few seconds" /> : null;
}
