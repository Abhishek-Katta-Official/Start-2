import type { ReactNode } from 'react';
import type { UiSkin } from '../skin/UiSkin';

export interface SkinProviderProps {
  skin: UiSkin;
  children: ReactNode;
}