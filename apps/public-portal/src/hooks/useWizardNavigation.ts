import { useState } from 'react';
import type { WizardNavigation } from '../types/WizardNavigation';

export function useWizardNavigation(stepCount: number): WizardNavigation {
  const [stepIndex, select] = useState(0);
  return { stepIndex, select, advance: () => select((index) => Math.min(index + 1, stepCount - 1)) };
}
