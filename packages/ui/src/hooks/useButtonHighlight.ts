import { useState } from 'react';
import type { ButtonHighlight } from '../types/ButtonHighlight';

export function useButtonHighlight(): ButtonHighlight {
  const [isHovered, setIsHovered] = useState(false);
  const [isFocused, setIsFocused] = useState(false);
  const [isPressed, setIsPressed] = useState(false);
  return {
    isHighlighted: isHovered || isFocused || isPressed,
    isPressed,
    handlers: {
      onHoverIn: () => setIsHovered(true),
      onHoverOut: () => setIsHovered(false),
      onFocus: () => setIsFocused(true),
      onBlur: () => setIsFocused(false),
      onPressIn: () => setIsPressed(true),
      onPressOut: () => setIsPressed(false),
    },
  };
}