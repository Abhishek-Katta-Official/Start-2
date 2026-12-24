import { motion } from '../constants/motion';
import type { PopupColorsProps } from '../types/PopupColorsProps';
import { FadingColors } from './FadingColors';
import { RotatingColors } from './RotatingColors';

export function PopupColors({ isReducedMotion, isBusy }: PopupColorsProps) {
  return isReducedMotion ? <FadingColors durationMs={motion.fadeMs} /> : <RotatingColors durationMs={isBusy ? motion.spinMs : motion.idleSpinMs} />;
}
