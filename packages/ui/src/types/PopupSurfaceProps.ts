import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';

export interface PopupSurfaceProps {
  isLoading?: boolean;
  hasFailed?: boolean;
  messages?: readonly string[];
  onRetry?: () => void;
  style?: StyleProp<ViewStyle>;
  children: ReactNode;
}