import { useContext } from 'react';
import type { UiSkin } from './UiSkin';
import { SkinContext } from './SkinContext';

export function useSkin(): UiSkin {
  return useContext(SkinContext);
}