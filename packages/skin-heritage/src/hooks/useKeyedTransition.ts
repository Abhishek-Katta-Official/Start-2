import { useEffect, useRef } from 'react';
import { Animated } from 'react-native';
import type { TransitionVariant } from '@matrimony/ui';
import { motion } from '../constants/motion';
import { toTransitionStyle } from '../helpers/toTransitionStyle';

export function useKeyedTransition(transitionKey: string, variant: TransitionVariant, isReducedMotion: boolean) {
  const progress = useRef(new Animated.Value(1)).current;
  useEffect(() => {
    progress.setValue(isReducedMotion ? 1 : 0);
    Animated.timing(progress, { toValue: 1, duration: isReducedMotion ? 0 : motion.durations[variant], easing: motion.easeOut, useNativeDriver: false }).start();
  }, [transitionKey, variant, isReducedMotion, progress]);
  return toTransitionStyle(progress, variant);
}