import { LinearGradient } from 'expo-linear-gradient';
import { Animated, StyleSheet, View } from 'react-native';
import { glowColors } from '../constants/glowColors';
import { usePulse } from '../hooks/usePulse';
import type { ColorMotionProps } from '../types/ColorMotionProps';

export function FadingColors({ durationMs }: ColorMotionProps) {
  const opacity = usePulse(durationMs);
  return (
    <View style={StyleSheet.absoluteFill}>
      <LinearGradient colors={glowColors.forward} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={StyleSheet.absoluteFill} />
      <Animated.View style={[StyleSheet.absoluteFill, { opacity }]}>
        <LinearGradient colors={glowColors.shifted} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={StyleSheet.absoluteFill} />
      </Animated.View>
    </View>
  );
}
