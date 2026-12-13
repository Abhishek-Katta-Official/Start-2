import { useEffect, useRef } from 'react';
import { Animated } from 'react-native';
import { motion } from '../constants/motion';

export function useFade(isVisible: boolean, durationMs: number, isReducedMotion: boolean): Animated.Value {
  const opacity = useRef(new Animated.Value(isVisible ? 1 : 0)).current;
  useEffect(() => {
    Animated.timing(opacity, { toValue: isVisible ? 1 : 0, duration: isReducedMotion ? 0 : durationMs, easing: motion.easeOut, useNativeDriver: false }).start();
  }, [isVisible, durationMs, isReducedMotion, opacity]);
  return opacity;
}