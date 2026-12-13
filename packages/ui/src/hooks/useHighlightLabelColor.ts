import { useSkin } from '../skin/useSkin';

export function useHighlightLabelColor(isHighlighted: boolean, restingColor: string): string {
  const skin = useSkin();
  return isHighlighted && skin.ButtonBackdrop && skin.buttonHighlightLabelColor ? skin.buttonHighlightLabelColor : restingColor;
}