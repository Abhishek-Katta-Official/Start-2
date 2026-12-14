import { useEffect, useRef } from 'react';
import { Animated, Easing } from 'react-native';
import { motion } from '../constants/motion';

export function useRotation(isReducedMotion: boolean, durationMs: number = motion.spinMs) {
  const turn = useRef(new Animated.Value(isReducedMotion ? 0.08 : 0)).current;
  useEffect(() => {
    const loop = Animated.loop(Animated.timing(turn, { toValue: 1, duration: durationMs, easing: Easing.linear, useNativeDriver: false }));
    if (!isReducedMotion) loop.start();
    return () => loop.stop();
  }, [durationMs, isReducedMotion, turn]);
  return turn.interpolate({ inputRange: [0, 1], outputRange: ['0deg', '360deg'] });
}