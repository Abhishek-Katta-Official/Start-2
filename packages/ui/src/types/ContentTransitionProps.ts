import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';
import type { TransitionVariant } from './TransitionVariant';

export interface ContentTransitionProps {
  transitionKey: string;
  variant: TransitionVariant;
  isReducedMotion: boolean;
  style?: StyleProp<ViewStyle>;
  children: ReactNode;
}