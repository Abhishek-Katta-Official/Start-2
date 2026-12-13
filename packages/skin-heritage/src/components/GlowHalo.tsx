import { LinearGradient } from 'expo-linear-gradient';
import { Animated, StyleSheet } from 'react-native';
import { threads } from '../constants/threads';
import { useRotation } from '../hooks/useRotation';
import type { GlowHaloProps } from '../types/GlowHaloProps';

const spread = 18;
const glowColors = ['transparent', threads.rosewood, threads.marigold, threads.indigo, 'transparent'] as const;

export function GlowHalo({ radius, isReducedMotion }: GlowHaloProps) {
  const rotate = useRotation(isReducedMotion);
  return (
    <Animated.View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.halo, { borderRadius: radius + spread }]}>
      <Animated.View style={[styles.spinner, { transform: [{ rotate }] }]}>
        <LinearGradient colors={glowColors} start={{ x: 0, y: 0.5 }} end={{ x: 1, y: 0.5 }} style={StyleSheet.absoluteFill} />
      </Animated.View>
    </Animated.View>
  );
}

const styles = StyleSheet.create({
  halo: { position: 'absolute', top: -spread, right: -spread, bottom: -spread, left: -spread, overflow: 'hidden', opacity: 0.7, filter: 'blur(16px)' },
  spinner: { position: 'absolute', top: '-100%', left: '-100%', width: '300%', height: '300%' },
});