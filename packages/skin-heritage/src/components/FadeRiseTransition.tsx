import { Animated } from 'react-native';
import type { ContentTransitionProps } from '@matrimony/ui';
import { useKeyedTransition } from '../hooks/useKeyedTransition';

export function FadeRiseTransition({ transitionKey, variant, isReducedMotion, style, children }: ContentTransitionProps) {
  const animated = useKeyedTransition(transitionKey, variant, isReducedMotion);
  return <Animated.View style={[style, animated]}>{children}</Animated.View>;
}