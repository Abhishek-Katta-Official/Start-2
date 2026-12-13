import type { UiSkin } from './UiSkin';
import { PlainAccent } from './PlainAccent';
import { PlainContentTransition } from './PlainContentTransition';
import { PlainPopupFrame } from './PlainPopupFrame';

export const plainSkin: UiSkin = {
  name: 'plain',
  ButtonBackdrop: null,
  buttonHighlightLabelColor: null,
  pressScale: 1,
  PopupFrame: PlainPopupFrame,
  ContentTransition: PlainContentTransition,
  Accent: PlainAccent,
};