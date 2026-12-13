import { useEffect, useRef } from 'react';
import { Animated, Easing } from 'react-native';
import { motion } from '../constants/motion';

export function useRotation(isReducedMotion: boolean) {
  const turn = useRef(new Animated.Value(isReducedMotion ? 0.08 : 0)).current;
  useEffect(() => {
    const loop = Animated.loop(Animated.timing(turn, { toValue: 1, duration: motion.spinMs, easing: Easing.linear, useNativeDriver: false }));
    if (!isReducedMotion) loop.start();
    return () => loop.stop();
  }, [isReducedMotion, turn]);
  return turn.interpolate({ inputRange: [0, 1], outputRange: ['0deg', '360deg'] });
}