import { Easing } from 'react-native';

export const motion = {
  easeOut: Easing.bezier(0.22, 1, 0.36, 1),
  entranceMs: 200,
  spinMs: 3000,
  idleSpinMs: 6000,
  fadeMs: 8000,
  messageMs: 3000,
  durations: { page: 240, tab: 180, drawer: 220 },
  offsets: { page: 8, tab: 4, drawer: -24 },
} as const;