import { useEffect, useRef } from 'react';
import { Animated, Easing } from 'react-native';
import { isNativeDriverAvailable } from '../constants/isNativeDriverAvailable';

export function useRotation(durationMs: number) {
  const turn = useRef(new Animated.Value(0)).current;
  useEffect(() => {
    const loop = Animated.loop(Animated.timing(turn, { toValue: 1, duration: durationMs, easing: Easing.linear, useNativeDriver: isNativeDriverAvailable }));
    loop.start();
    return () => loop.stop();
  }, [durationMs, turn]);
  return turn.interpolate({ inputRange: [0, 1], outputRange: ['0deg', '360deg'] });
}
