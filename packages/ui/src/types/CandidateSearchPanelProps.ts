import type { ReactNode } from 'react';
import type { SearchCandidate, SearchWorkspaceApi } from '@matrimony/api-client';
import type { ProfileCardLayout } from './ProfileCardLayout';

export interface CandidateSearchPanelProps {
  api: SearchWorkspaceApi;
  cacheKey: string;
  renderActions?: (candidate: SearchCandidate) => ReactNode;
  onOpenProfile?: () => void;
  resultLayout?: ProfileCardLayout;
}
