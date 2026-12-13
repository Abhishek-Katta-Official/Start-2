import type { StyleProp, ViewStyle } from 'react-native';
import type { SkinAccentKind } from './SkinAccentKind';

export interface SkinAccentProps {
  kind: SkinAccentKind;
  size?: number;
  style?: StyleProp<ViewStyle>;
}