import { popupMessages } from '../../constants/popupMessages';
import { usePopupLoadingPhase } from '../../hooks/usePopupLoadingPhase';
import { useReducedMotion } from '../../hooks/useReducedMotion';
import { useSkin } from '../../skin/useSkin';
import type { PopupSurfaceProps } from '../../types/PopupSurfaceProps';

export function PopupSurface({ isLoading = false, hasFailed = false, messages = popupMessages, onRetry, style, children }: PopupSurfaceProps) {
  const { PopupFrame } = useSkin();
  const phase = usePopupLoadingPhase(isLoading, hasFailed);
  const isReducedMotion = useReducedMotion();
  return (
    <PopupFrame phase={phase} messages={messages} isReducedMotion={isReducedMotion} onRetry={onRetry} style={style}>
      {children}
    </PopupFrame>
  );
}