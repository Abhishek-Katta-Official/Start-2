import { Animated, Image, StyleSheet, View } from 'react-native';
import { colorMode, skinTokens } from '@matrimony/config';
import type { ButtonBackdropProps } from '@matrimony/ui';
import { hoverPatterns } from '../constants/hoverPatterns';
import { useFade } from '../hooks/useFade';

const hover = skinTokens.buttonHover;

export function TextileButtonBackdrop({ variant, isHighlighted, isReducedMotion }: ButtonBackdropProps) {
  const opacity = useFade(isHighlighted, hover ? hover.durationMs : 180, isReducedMotion);
  const pattern = hoverPatterns[(variant === 'gold' ? hover?.celebration : hover?.signature) ?? 'banarasiPaisley'];
  return (
    <Animated.View pointerEvents="none" accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[StyleSheet.absoluteFill, { opacity }]}>
      <Image source={pattern} resizeMode="cover" style={StyleSheet.absoluteFill} />
      <View style={[StyleSheet.absoluteFill, styles.overlay]} />
    </Animated.View>
  );
}

const styles = StyleSheet.create({
  overlay: { backgroundColor: hover ? hover.overlay[colorMode].color : 'transparent', opacity: hover ? hover.overlay[colorMode].opacity : 0 },
});