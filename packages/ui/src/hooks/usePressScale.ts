import { useEffect, useRef } from 'react';
import { Animated } from 'react-native';
import { useSkin } from '../skin/useSkin';
import { useReducedMotion } from './useReducedMotion';

export function usePressScale(isPressed: boolean) {
  const { pressScale } = useSkin();
  const isReducedMotion = useReducedMotion();
  const scale = useRef(new Animated.Value(1)).current;
  useEffect(() => {
    Animated.spring(scale, { toValue: isPressed && !isReducedMotion ? pressScale : 1, speed: 40, bounciness: 4, useNativeDriver: false }).start();
  }, [isPressed, isReducedMotion, pressScale, scale]);
  return { transform: [{ scale }] };
}