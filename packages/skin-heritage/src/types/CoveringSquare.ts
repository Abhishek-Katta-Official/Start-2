import type { LayoutChangeEvent, ViewStyle } from 'react-native';

export interface CoveringSquare {
  style: ViewStyle;
  measure: (event: LayoutChangeEvent) => void;
}
