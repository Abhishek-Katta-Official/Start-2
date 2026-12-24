import { StyleSheet, View } from 'react-native';
import type { GlowHaloProps } from '../types/GlowHaloProps';
import { PopupColors } from './PopupColors';

const spread = 20;
const edge = 3;

export function GlowHalo({ radius, isReducedMotion, isBusy = false }: GlowHaloProps) {
  return (
    <View aria-hidden pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={StyleSheet.absoluteFill}>
      <View style={[styles.halo, { borderRadius: radius + spread, opacity: isBusy ? 1 : 0.85 }]}>
        <PopupColors isReducedMotion={isReducedMotion} isBusy={isBusy} />
      </View>
      <View style={[styles.edge, { borderRadius: radius + edge }]}>
        <PopupColors isReducedMotion={isReducedMotion} isBusy={isBusy} />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  halo: { position: 'absolute', top: -spread, right: -spread, bottom: -spread, left: -spread, overflow: 'hidden', filter: 'blur(16px)' },
  edge: { position: 'absolute', top: -edge, right: -edge, bottom: -edge, left: -edge, overflow: 'hidden' },
});
