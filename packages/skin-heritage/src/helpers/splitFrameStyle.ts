import { palettes } from '@matrimony/config';
import { StyleSheet, type StyleProp, type ViewStyle } from 'react-native';
import { frameKeys } from '../constants/frameKeys';
import type { FrameStyles } from '../types/FrameStyles';

export function splitFrameStyle(style: StyleProp<ViewStyle>): FrameStyles {
  const flat: Record<string, unknown> = { ...(StyleSheet.flatten(style) ?? {}) };
  const frame = Object.fromEntries(frameKeys.filter((key) => key in flat).map((key) => [key, flat[key]]));
  const surface = Object.fromEntries(Object.entries(flat).filter(([key]) => !(frameKeys as readonly string[]).includes(key)));
  const radius = [flat.borderRadius, flat.borderTopLeftRadius, 16].find((value) => typeof value === 'number') as number;
  const backing = 'backgroundColor' in flat ? {} : { backgroundColor: palettes.dark.colors.surface, borderRadius: radius, overflow: 'hidden' };
  return { frame: frame as ViewStyle, surface: { ...backing, ...surface } as ViewStyle, radius };
}