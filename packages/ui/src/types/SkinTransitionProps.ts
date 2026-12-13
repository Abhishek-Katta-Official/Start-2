import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';
import type { TransitionVariant } from './TransitionVariant';

export interface SkinTransitionProps {
  transitionKey: string;
  variant?: TransitionVariant;
  style?: StyleProp<ViewStyle>;
  children: ReactNode;
}