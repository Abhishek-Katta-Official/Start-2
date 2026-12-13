import { useState } from 'react';
import type { OverflowAction } from '../types/OverflowAction';

export function useOverflowMenu() {
  const [isOpen, setIsOpen] = useState(false);
  const run = (action: OverflowAction) => (setIsOpen(false), action.onPress());
  return { isOpen, run, open: () => setIsOpen(true), close: () => setIsOpen(false) };
}
