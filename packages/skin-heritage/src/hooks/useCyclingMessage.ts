import { useEffect, useState } from 'react';
import type { PopupPhase } from '@matrimony/ui';
import { loaderCopy } from '../constants/loaderCopy';
import { motion } from '../constants/motion';

export function useCyclingMessage(messages: readonly string[], phase: PopupPhase, isReducedMotion: boolean): string {
  const [index, setIndex] = useState(0);
  useEffect(() => {
    const timer = setInterval(() => setIndex((current) => (current + 1) % Math.max(messages.length, 1)), isReducedMotion ? motion.messageMs * 2 : motion.messageMs);
    return () => clearInterval(timer);
  }, [messages, isReducedMotion]);
  return phase === 'slow' ? loaderCopy.slow : messages[index] ?? '';
}