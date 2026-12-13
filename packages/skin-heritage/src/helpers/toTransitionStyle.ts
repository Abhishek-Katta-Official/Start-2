import type { Animated } from 'react-native';
import type { TransitionVariant } from '@matrimony/ui';
import { motion } from '../constants/motion';

export function toTransitionStyle(progress: Animated.Value, variant: TransitionVariant) {
  const offset = progress.interpolate({ inputRange: [0, 1], outputRange: [motion.offsets[variant], 0] });
  return { opacity: progress, transform: [variant === 'drawer' ? { translateX: offset } : { translateY: offset }] };
}