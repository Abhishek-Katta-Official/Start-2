import type { SkinProviderProps } from '../types/SkinProviderProps';
import { SkinContext } from './SkinContext';

export function SkinProvider({ skin, children }: SkinProviderProps) {
  return <SkinContext.Provider value={skin}>{children}</SkinContext.Provider>;
}