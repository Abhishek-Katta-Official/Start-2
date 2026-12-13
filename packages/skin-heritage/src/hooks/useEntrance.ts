import { useEffect, useRef } from 'react';
import { Animated } from 'react-native';
import { motion } from '../constants/motion';

export function useEntrance(isReducedMotion: boolean) {
  const progress = useRef(new Animated.Value(isReducedMotion ? 1 : 0)).current;
  useEffect(() => {
    Animated.timing(progress, { toValue: 1, duration: isReducedMotion ? 0 : motion.entranceMs, easing: motion.easeOut, useNativeDriver: false }).start();
  }, [isReducedMotion, progress]);
  return { opacity: progress, transform: [{ scale: progress.interpolate({ inputRange: [0, 1], outputRange: [0.98, 1] }) }] };
}