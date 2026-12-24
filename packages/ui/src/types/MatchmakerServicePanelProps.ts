import type { MatchmakerServiceApi } from '@matrimony/api-client';

export interface MatchmakerServicePanelProps {
  api: MatchmakerServiceApi;
  cacheKey: string;
  onViewProfile?: (profileId: string) => void;
  onFindBureau?: () => void;
}
