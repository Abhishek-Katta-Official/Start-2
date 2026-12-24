import { skinTokens } from '@matrimony/config';

const { rosewood, marigold, indigo } = skinTokens.threads.dark;

export const glowColors = {
  forward: [rosewood, marigold, indigo, rosewood],
  shifted: [indigo, rosewood, marigold, indigo],
} as const;
