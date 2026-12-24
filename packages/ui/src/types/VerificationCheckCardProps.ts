import type { VerificationWorkspaceApi } from '@matrimony/api-client';
import type { VerificationCheckView } from './VerificationCheckView';

export interface VerificationCheckCardProps {
  check: VerificationCheckView;
  api: VerificationWorkspaceApi;
  onChanged: () => Promise<unknown>;
}
