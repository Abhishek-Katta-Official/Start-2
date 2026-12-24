import { Animated, StyleSheet, View } from 'react-native';
import { colors } from '@matrimony/config';
import type { PopupFrameProps } from '@matrimony/ui';
import { splitFrameStyle } from '../helpers/splitFrameStyle';
import { useEntrance } from '../hooks/useEntrance';
import { GlowHalo } from './GlowHalo';
import { LoaderStatus } from './LoaderStatus';
import { PopupColors } from './PopupColors';

export function GlowPopupFrame({ phase, messages, isReducedMotion, onRetry, style, children }: PopupFrameProps) {
  const entrance = useEntrance(isReducedMotion);
  const styles = splitFrameStyle(style);
  const isBusy = phase === 'loading' || phase === 'slow' || phase === 'failed';
  return (
    <Animated.View style={[styles.frame, entrance]}>
      <GlowHalo radius={styles.radius} isReducedMotion={isReducedMotion} isBusy={phase === 'loading' || phase === 'slow'} />
      <View style={[styles.surface, layout.surface]}>
        {children}
        {isBusy && (
          <View accessibilityRole="progressbar" accessibilityLiveRegion="polite" style={[layout.status, { borderRadius: styles.radius }]}>
            <View aria-hidden pointerEvents="none" style={layout.wash}>
              <PopupColors isReducedMotion={isReducedMotion} isBusy={phase !== 'failed'} />
            </View>
            <LoaderStatus phase={phase} messages={messages} isReducedMotion={isReducedMotion} onRetry={onRetry} />
          </View>
        )}
      </View>
    </Animated.View>
  );
}

const layout = StyleSheet.create({
  surface: { flexGrow: 1, alignSelf: 'stretch' },
  status: { position: 'absolute', top: 0, right: 0, bottom: 0, left: 0, alignItems: 'center', justifyContent: 'center', overflow: 'hidden', backgroundColor: colors.surface },
  wash: { ...StyleSheet.absoluteFill, opacity: 0.28 },
});