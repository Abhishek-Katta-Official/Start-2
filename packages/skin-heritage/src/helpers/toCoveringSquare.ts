import type { ViewStyle } from 'react-native';

export function toCoveringSquare(width: number, height: number): ViewStyle {
  const side = Math.ceil(Math.hypot(width, height));
  return { position: 'absolute', top: (height - side) / 2, left: (width - side) / 2, width: side, height: side };
}
