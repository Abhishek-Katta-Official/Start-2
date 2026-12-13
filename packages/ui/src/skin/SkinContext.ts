import { createContext } from 'react';
import type { UiSkin } from './UiSkin';
import { plainSkin } from './plainSkin';

export const SkinContext = createContext<UiSkin>(plainSkin);