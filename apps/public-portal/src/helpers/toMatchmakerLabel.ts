import type { Matchmaker } from '@matrimony/api-client';

export const toMatchmakerLabel = (matchmaker: Matchmaker) => (matchmaker.hasRoom ? matchmaker.displayName : `${matchmaker.displayName} (no room right now)`);
