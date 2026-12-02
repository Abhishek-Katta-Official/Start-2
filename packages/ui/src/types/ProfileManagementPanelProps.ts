import type { ProfileWorkspaceApi } from '@matrimony/api-client';

export interface ProfileManagementPanelProps {
  api: ProfileWorkspaceApi;
  cacheKey: string;
  canRestoreArchived?: boolean;
}
