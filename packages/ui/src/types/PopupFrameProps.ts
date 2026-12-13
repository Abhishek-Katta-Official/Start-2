import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';
import type { PopupPhase } from './PopupPhase';

export interface PopupFrameProps {
  phase: PopupPhase;
  messages: readonly string[];
  isReducedMotion: boolean;
  onRetry?: () => void;
  style?: StyleProp<ViewStyle>;
  children: ReactNode;
}