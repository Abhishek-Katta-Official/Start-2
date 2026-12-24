import { LinearGradient } from 'expo-linear-gradient';
import { Animated, StyleSheet, View } from 'react-native';
import { glowColors } from '../constants/glowColors';
import { useCoveringSquare } from '../hooks/useCoveringSquare';
import { useRotation } from '../hooks/useRotation';
import type { ColorMotionProps } from '../types/ColorMotionProps';

export function RotatingColors({ durationMs }: ColorMotionProps) {
  const rotate = useRotation(durationMs);
  const square = useCoveringSquare();
  return (
    <View onLayout={square.measure} style={StyleSheet.absoluteFill}>
      <Animated.View style={[square.style, { transform: [{ rotate }] }]}>
        <LinearGradient colors={glowColors.forward} start={{ x: 0, y: 0.5 }} end={{ x: 1, y: 0.5 }} style={StyleSheet.absoluteFill} />
      </Animated.View>
    </View>
  );
}
