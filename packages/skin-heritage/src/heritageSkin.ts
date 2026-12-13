import { colorMode, skinTokens } from '@matrimony/config';
import { plainSkin, type UiSkin } from '@matrimony/ui';
import { FadeRiseTransition } from './components/FadeRiseTransition';
import { GlowPopupFrame } from './components/GlowPopupFrame';
import { TextileAccent } from './components/TextileAccent';
import { TextileButtonBackdrop } from './components/TextileButtonBackdrop';

export const heritageSkin: UiSkin = {
  name: 'heritage',
  ButtonBackdrop: skinTokens.buttonHover ? TextileButtonBackdrop : null,
  buttonHighlightLabelColor: skinTokens.buttonHover ? skinTokens.buttonHover.overlay[colorMode].text : null,
  pressScale: 0.97,
  PopupFrame: GlowPopupFrame,
  ContentTransition: FadeRiseTransition,
  Accent: skinTokens.isTextileEnabled ? TextileAccent : plainSkin.Accent,
};