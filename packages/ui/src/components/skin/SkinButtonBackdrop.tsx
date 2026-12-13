import { useReducedMotion } from '../../hooks/useReducedMotion';
import { useSkin } from '../../skin/useSkin';
import type { SkinButtonBackdropProps } from '../../types/SkinButtonBackdropProps';

export function SkinButtonBackdrop({ variant, isHighlighted }: SkinButtonBackdropProps) {
  const { ButtonBackdrop } = useSkin();
  const isReducedMotion = useReducedMotion();
  return ButtonBackdrop ? <ButtonBackdrop variant={variant} isHighlighted={isHighlighted} isReducedMotion={isReducedMotion} /> : null;
}