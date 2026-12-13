import type { ComponentType } from 'react';
import type { ButtonBackdropProps } from '../types/ButtonBackdropProps';
import type { ContentTransitionProps } from '../types/ContentTransitionProps';
import type { PopupFrameProps } from '../types/PopupFrameProps';
import type { SkinAccentProps } from '../types/SkinAccentProps';

export interface UiSkin {
  name: string;
  ButtonBackdrop: ComponentType<ButtonBackdropProps> | null;
  buttonHighlightLabelColor: string | null;
  pressScale: number;
  PopupFrame: ComponentType<PopupFrameProps>;
  ContentTransition: ComponentType<ContentTransitionProps>;
  Accent: ComponentType<SkinAccentProps>;
}