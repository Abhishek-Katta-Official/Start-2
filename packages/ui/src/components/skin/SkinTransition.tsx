import { useReducedMotion } from '../../hooks/useReducedMotion';
import { useSkin } from '../../skin/useSkin';
import type { SkinTransitionProps } from '../../types/SkinTransitionProps';

export function SkinTransition({ transitionKey, variant = 'page', style, children }: SkinTransitionProps) {
  const { ContentTransition } = useSkin();
  const isReducedMotion = useReducedMotion();
  return (
    <ContentTransition transitionKey={transitionKey} variant={variant} isReducedMotion={isReducedMotion} style={style}>
      {children}
    </ContentTransition>
  );
}