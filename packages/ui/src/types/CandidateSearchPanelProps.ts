import type { ReactNode } from 'react';
import type { SearchCandidate, SearchWorkspaceApi } from '@matrimony/api-client';

export interface CandidateSearchPanelProps {
  api: SearchWorkspaceApi;
  cacheKey: string;
  renderActions?: (candidate: SearchCandidate) => ReactNode;
  onOpenProfile?: () => void;
}
