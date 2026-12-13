import { View } from 'react-native';
import type { ContentTransitionProps } from '../types/ContentTransitionProps';

export function PlainContentTransition({ style, children }: ContentTransitionProps) {
  return <View style={style}>{children}</View>;
}