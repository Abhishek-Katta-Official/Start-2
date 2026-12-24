import { useEffect, useRef } from 'react';
import { Animated, Easing } from 'react-native';
import { isNativeDriverAvailable } from '../constants/isNativeDriverAvailable';

export function usePulse(durationMs: number): Animated.AnimatedInterpolation<number> {
  const progress = useRef(new Animated.Value(0)).current;
  useEffect(() => {
    const loop = Animated.loop(Animated.timing(progress, { toValue: 1, duration: durationMs, easing: Easing.linear, useNativeDriver: isNativeDriverAvailable }));
    loop.start();
    return () => loop.stop();
  }, [durationMs, progress]);
  return progress.interpolate({ inputRange: [0, 0.5, 1], outputRange: [0, 1, 0] });
}
