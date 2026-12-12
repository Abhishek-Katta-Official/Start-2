import type { AudienceVisibility } from '@matrimony/api-client';

export const audienceLabels: Record<AudienceVisibility, string> = {
  Everyone: 'Everyone',
  Members: 'Members',
  Connections: 'Connections',
  Nobody: 'Nobody',
};
