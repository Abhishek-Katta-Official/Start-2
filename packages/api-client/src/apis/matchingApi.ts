import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MatchOverride } from '../types/MatchOverride';
import type { MatchOverrideRequest } from '../types/MatchOverrideRequest';
import type { MatchRecalculation } from '../types/MatchRecalculation';
import type { MatchRecommendation } from '../types/MatchRecommendation';
import type { MatchScoringSettings } from '../types/MatchScoringSettings';
import type { MatchScoringSettingsRequest } from '../types/MatchScoringSettingsRequest';

export const matchingApi = {
  listMyRecommendations: () => requestJson<MatchRecommendation[]>(apiUrl('matching/recommendations')),
  dismiss: (candidateUserId: string) =>
    requestJson<MatchRecommendation[]>(apiUrl(`matching/recommendations/${candidateUserId}/dismiss`), { method: 'POST' }),
  listForMember: (memberUserId: string) => requestJson<MatchRecommendation[]>(apiUrl(`matching/members/${memberUserId}/recommendations`)),
  listOverrides: (memberUserId: string) =>
    requestJson<MatchOverride[]>(apiUrl(`matching/overrides?memberUserId=${encodeURIComponent(memberUserId)}`)),
  addOverride: (body: MatchOverrideRequest) =>
    requestJson<MatchOverride>(apiUrl('matching/overrides'), { method: 'POST', body: JSON.stringify(body) }),
  removeOverride: (id: string) => requestJson<void>(apiUrl(`matching/overrides/${id}`), { method: 'DELETE' }),
  readSettings: () => requestJson<MatchScoringSettings>(apiUrl('matching/weights')),
  saveSettings: (body: MatchScoringSettingsRequest) =>
    requestJson<MatchScoringSettings>(apiUrl('matching/weights'), { method: 'PUT', body: JSON.stringify(body) }),
  recalculateAll: () => requestJson<MatchRecalculation>(apiUrl('matching/recalculate'), { method: 'POST' }),
};
